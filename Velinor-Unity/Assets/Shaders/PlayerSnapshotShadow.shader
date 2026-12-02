Shader "Velinor/PlayerSnapshotShadow"
{
    Properties
    {
        [PerRendererData] _MainTex("Sprite", 2D) = "white" {}
        _ShadowTexture("Captured silhouette", 2D) = "black" {}
        _BaseColor("Shadow color", Color) = (0,0,0,0.6)
        _ShadowShear("Shear", Float) = 0
        _BlurSize("Blur Size", Range(0, 0.05)) = 0.01
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_ShadowTexture);
            SAMPLER(sampler_ShadowTexture);
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float _ShadowShear;
                float _BlurSize;
            CBUFFER_END
            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };
            Varyings Vert(Attributes input)
            {
                Varyings output;
                float3 positionOS = input.positionOS.xyz;
                positionOS.x += _ShadowShear * positionOS.y;
                output.positionCS = TransformObjectToHClip(positionOS);
                // Sample the unchanged image while shearing its rendered vertices.
                output.uv = float2(input.positionOS.x + 0.5, input.positionOS.y);
                return output;
            }
            half4 Frag(Varyings input) : SV_Target
            {
                // Multi-tap blur for fuzzy edges
                float2 uv = input.uv;
                float step = _BlurSize;
                
                half alpha = 0;
                alpha += SAMPLE_TEXTURE2D(_ShadowTexture, sampler_ShadowTexture, uv + float2(-step, -step)).a;
                alpha += SAMPLE_TEXTURE2D(_ShadowTexture, sampler_ShadowTexture, uv + float2(0, -step)).a;
                alpha += SAMPLE_TEXTURE2D(_ShadowTexture, sampler_ShadowTexture, uv + float2(step, -step)).a;
                
                alpha += SAMPLE_TEXTURE2D(_ShadowTexture, sampler_ShadowTexture, uv + float2(-step, 0)).a;
                alpha += SAMPLE_TEXTURE2D(_ShadowTexture, sampler_ShadowTexture, uv + float2(0, 0)).a;
                alpha += SAMPLE_TEXTURE2D(_ShadowTexture, sampler_ShadowTexture, uv + float2(step, 0)).a;
                
                alpha += SAMPLE_TEXTURE2D(_ShadowTexture, sampler_ShadowTexture, uv + float2(-step, step)).a;
                alpha += SAMPLE_TEXTURE2D(_ShadowTexture, sampler_ShadowTexture, uv + float2(0, step)).a;
                alpha += SAMPLE_TEXTURE2D(_ShadowTexture, sampler_ShadowTexture, uv + float2(step, step)).a;
                
                alpha /= 9.0;
                
                return half4(_BaseColor.rgb, alpha * _BaseColor.a);
            }
            ENDHLSL
        }
    }
}
