Shader "Custom/SpriteSilhouette"
{
    Properties
    {
        // Dummy MainTex property for compatibility with Unity AI Assistant and other tools
        _MainTex ("Main Texture (Unused)", 2D) = "white" {}
        
        [PerRendererData] _BaseMap ("Sprite Texture", 2D) = "white" {}
        _BaseColor ("Shadow Color", Color) = (0,0,0,0.5)
        _ShadowShear ("Shear", Float) = 0
        _ShadowTaper ("Taper", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "RenderType"="Transparent"
            "Queue"="Transparent"
            "RenderPipeline"="UniversalPipeline"
        }

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS   : POSITION;
                float2 uv           : TEXCOORD0;
                float4 color        : COLOR;
            };

            struct Varyings
            {
                float4 positionCS   : SV_POSITION;
                float2 uv           : TEXCOORD0;
                float4 color        : COLOR;
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float _ShadowShear;
                float _ShadowTaper;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                float3 positionOS = input.positionOS.xyz;
                
                // Apply shear and taper
                // Assume Y=0 is the foot pivot
                positionOS.x += _ShadowShear * positionOS.y;
                positionOS.x *= (1.0 + _ShadowTaper * positionOS.y);
                
                output.positionCS = TransformObjectToHClip(positionOS);
                output.uv = input.uv;
                output.color = input.color;
                return output;
            }

            float4 frag(Varyings input) : SV_Target
            {
                float4 texColor = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv);
                // Silhouette: Use alpha from texture, color from material
                float4 finalColor = _BaseColor;
                finalColor.a *= texColor.a * input.color.a;
                return finalColor;
            }
            ENDHLSL
        }
    }
}
