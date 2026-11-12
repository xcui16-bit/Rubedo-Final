// URP 漫画风二分卡通 shader
// - 亮/暗硬切，暗面 = 原色 × 阴影色（不是黑）
// - 明暗交界处可加网点（screentone）过渡
// - 接收/投射实时阴影，阴影也会变成同样的阴影色
// - 反向外壳描边
// 属性名沿用 URP/Lit 的 _BaseMap / _BaseColor，换 shader 时贴图保留
Shader "Custom/MangaToon"
{
    Properties
    {
        _BaseMap ("Base Map", 2D) = "white" {}
        _BaseColor ("Base Color", Color) = (1,1,1,1)

        [Header(Two Tone)]
        _ShadowColor ("Shadow Tint", Color) = (0.55,0.5,0.75,1)
        _Threshold ("Light/Shadow Threshold", Range(0,1)) = 0.5
        _EdgeSoftness ("Edge Softness", Range(0.001,0.2)) = 0.01
        _ReceiveShadow ("Receive Shadow Strength", Range(0,1)) = 0

        [Header(Light Direction)]
        [Toggle] _UseCustomLight ("Use Custom Light Direction", Float) = 1
        _CustomLightDir ("Custom Light Direction (toward light)", Vector) = (0.5,1,0.3,0)

        [Header(Halftone Screentone)]
        [Toggle] _Halftone ("Enable Halftone", Float) = 1
        _HalftoneSize ("Dot Spacing (pixels)", Range(2,30)) = 7
        _HalftoneWidth ("Halftone Band Width", Range(0.01,0.5)) = 0.15

        [Header(Outline)]
        _OutlineColor ("Outline Color", Color) = (0.2,0.12,0.18,1)
        _OutlineWidth ("Outline Width", Range(0,5)) = 1
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);

        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            half4 _ShadowColor;
            half _Threshold;
            half _EdgeSoftness;
            half _ReceiveShadow;
            half _UseCustomLight;
            float4 _CustomLightDir;
            half _Halftone;
            half _HalftoneSize;
            half _HalftoneWidth;
            half4 _OutlineColor;
            half _OutlineWidth;
        CBUFFER_END
        ENDHLSL

        // ---------- 主体 ----------
        Pass
        {
            Name "MangaForward"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv         : TEXCOORD0;
                float3 normalWS   : TEXCOORD1;
                float3 positionWS : TEXCOORD2;
            };

            Varyings vert (Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.normalWS   = TransformObjectToWorldNormal(v.normalOS);
                o.uv         = TRANSFORM_TEX(v.uv, _BaseMap);
                return o;
            }

            half4 frag (Varyings i) : SV_Target
            {
                half4 baseCol = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv) * _BaseColor;
                half3 litCol    = baseCol.rgb;
                half3 shadowCol = baseCol.rgb * _ShadowColor.rgb;

                // 光方向：自定义 或 场景主光
                Light mainLight = GetMainLight(TransformWorldToShadowCoord(i.positionWS));
                float3 L = mainLight.direction;
                if (_UseCustomLight > 0.5h || dot(L, L) < 0.001)
                    L = normalize(_CustomLightDir.xyz + 1e-5);

                // 亮暗分界只看法线朝向（half-lambert, 0~1，0.5 = 正好一半）
                half ndl = dot(normalize(i.normalWS), L) * 0.5h + 0.5h;

                // 投影单独叠加，强度可调（0 = 完全不受投影影响）
                half shadow = lerp(1.0h, mainLight.shadowAttenuation, _ReceiveShadow);
                half light = ndl * shadow;

                // 二分：硬切
                half lit = smoothstep(_Threshold - _EdgeSoftness, _Threshold + _EdgeSoftness, light);
                half3 col = lerp(shadowCol, litCol, lit);

                // 网点：亮面靠近交界线的一段，点越靠近交界越大
                if (_Halftone > 0.5h)
                {
                    float2 p = i.positionCS.xy / _HalftoneSize;
                    p = float2(p.x - p.y, p.x + p.y) * 0.7071;   // 旋转 45°，更像漫画网点
                    float2 cell = frac(p) - 0.5;
                    half tone = saturate((light - _Threshold) / _HalftoneWidth); // 0 交界 → 1 远离
                    half radius = (1.0h - tone) * 0.6h;
                    half dotMask = step(length(cell), radius) * lit;
                    col = lerp(col, shadowCol, dotMask);
                }

                return half4(col, 1);
            }
            ENDHLSL
        }

        // ---------- 描边（反向外壳） ----------
        Pass
        {
            Name "Outline"
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Front

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; };
            struct Varyings   { float4 positionCS : SV_POSITION; };

            Varyings vert (Attributes v)
            {
                Varyings o;
                float4 posCS = TransformObjectToHClip(v.positionOS.xyz);
                float3 nWS = TransformObjectToWorldNormal(v.normalOS);
                float2 nCS = normalize(TransformWorldToHClipDir(nWS).xy + 1e-5);
                // 屏幕空间等宽描边，远近粗细一致
                posCS.xy += nCS * _OutlineWidth * 0.005 * posCS.w;
                o.positionCS = posCS;
                return o;
            }

            half4 frag (Varyings i) : SV_Target { return _OutlineColor; }
            ENDHLSL
        }

        // ---------- 投射阴影 ----------
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On ZTest LEqual ColorMask 0

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            float3 _LightDirection;

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; };
            struct Varyings   { float4 positionCS : SV_POSITION; };

            Varyings vert (Attributes v)
            {
                Varyings o;
                float3 posWS = TransformObjectToWorld(v.positionOS.xyz);
                float3 nWS   = TransformObjectToWorldNormal(v.normalOS);
                float4 posCS = TransformWorldToHClip(ApplyShadowBias(posWS, nWS, _LightDirection));
                #if UNITY_REVERSED_Z
                    posCS.z = min(posCS.z, UNITY_NEAR_CLIP_VALUE);
                #else
                    posCS.z = max(posCS.z, UNITY_NEAR_CLIP_VALUE);
                #endif
                o.positionCS = posCS;
                return o;
            }

            half4 frag (Varyings i) : SV_Target { return 0; }
            ENDHLSL
        }

        UsePass "Universal Render Pipeline/Unlit/DepthOnly"
    }
    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
