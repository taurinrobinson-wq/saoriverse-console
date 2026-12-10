Shader "Custom/Skybox_MovingClouds"
{
    Properties
    {
        // Dummy MainTex property for compatibility with Unity AI Assistant and other tools
        // that expect materials to have a _MainTex property. This shader uses procedural
        // noise instead of textures, so this property is unused but required for compatibility.
        _MainTex ("Main Texture (Unused)", 2D) = "white" {}
        
        [Header(Sky Colors)]
        _SkyColor ("Sky Color", Color) = (0.1, 0.3, 0.7, 1)
        _HorizonColor ("Horizon Color", Color) = (0.6, 0.8, 1.0, 1)
        _GroundColor ("Ground Color", Color) = (0.2, 0.2, 0.2, 1)
        _GradientExponent ("Gradient Falloff", Range(0.1, 5)) = 1.0
        
        [Header(Clouds)]
        [KeywordEnum(Cirrus, Altocumulus, Cumulus, Stratus, Nimbus)] _CloudType ("Cloud Type", Float) = 1
        [Toggle] _AnimateClouds ("Animate Clouds", Float) = 1
        _CloudColor ("Cloud Color", Color) = (1, 1, 1, 1)
        _CloudShadowColor ("Cloud Shadow Color", Color) = (0.4, 0.4, 0.5, 1)
        _CloudShadowDirection ("Cloud Shadow Direction", Vector) = (1, 1, 0, 0)
        _CloudVolumetricScale ("Cloud Volume Strength", Range(0, 1)) = 0.5
        _CloudShadowOffset ("Cloud Shadow Offset", Range(0, 0.5)) = 0.1
        _CloudSpeed ("Cloud Speed", Vector) = (0.005, 0.002, 0, 0)
        _CloudScale ("Cloud Scale", Float) = 20
        _CloudCoverage ("Cloud Coverage", Range(0, 1)) = 0.5
        _CloudGranularity ("Cloud Granularity", Range(0, 1)) = 0.8
        
        [Header(Sun)]
        _SunColor ("Sun Color", Color) = (1, 1, 0.8, 1)
        _SunSize ("Sun Size", Range(0, 0.1)) = 0.01
        _SunSharpness ("Sun Sharpness", Range(0, 1)) = 0.98
    }

    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma shader_feature _CLOUDTYPE_CIRRUS _CLOUDTYPE_ALTOCUMULUS _CLOUDTYPE_CUMULUS _CLOUDTYPE_STRATUS _CLOUDTYPE_NIMBUS
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 viewDir : TEXCOORD0;
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _SkyColor;
                float4 _HorizonColor;
                float4 _GroundColor;
                float _GradientExponent;
                float _AnimateClouds;
                float4 _CloudColor;
                float4 _CloudShadowColor;
                float2 _CloudShadowDirection;
                float _CloudVolumetricScale;
                float _CloudShadowOffset;
                float2 _CloudSpeed;
                float _CloudScale;
                float _CloudCoverage;
                float _CloudGranularity;
                float4 _SunColor;
                float _SunSize;
                float _SunSharpness;
            CBUFFER_END

            float hash(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float noise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                float2 u = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(hash(i + float2(0, 0)), hash(i + float2(1, 0)), u.x),
                            lerp(hash(i + float2(0, 1)), hash(i + float2(1, 1)), u.x), u.y);
            }

            float fbm(float2 p, int octaves)
            {
                float v = 0.0;
                float a = 0.5;
                float2 shift = float2(100.0, 100.0);
                for (int i = 0; i < octaves; ++i)
                {
                    v += a * noise(p);
                    p = p * 2.1 + shift;
                    a *= 0.5;
                }
                return v;
            }

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.viewDir = input.positionOS.xyz;
                return output;
            }

            float4 frag(Varyings input) : SV_Target
            {
                float3 viewDir = normalize(input.viewDir);
                float y = viewDir.y;
                
                // 1. Sky Gradient - Improved falloff mapping
                // Using 1.0 - saturate(1.0 - y) to ensure y=1 is fully SkyColor
                float gradientFactor = pow(saturate(y), 1.0 / _GradientExponent);
                float3 skyBase = lerp(_HorizonColor.rgb, _SkyColor.rgb, gradientFactor);
                
                // Ground blend
                skyBase = lerp(skyBase, _GroundColor.rgb, saturate(-y * 20.0));

                // 2. Sun
                Light mainLight = GetMainLight();
                float3 mainLightDir = mainLight.direction;
                float sunDoc = dot(viewDir, mainLightDir);
                float sun = smoothstep(1.0 - _SunSize, 1.0 - _SunSize * (1.0 - _SunSharpness), sunDoc);
                skyBase += sun * _SunColor.rgb * mainLight.color;

                // 3. Clouds
                if (y > 0.0)
                {
                    float2 cloudUV = viewDir.xz / (viewDir.y + 0.1);
                    float2 baseUV = cloudUV * _CloudScale + _Time.y * _CloudSpeed * _AnimateClouds;
                    
                    float cloudNoise = 0;
                    
                    #if defined(_CLOUDTYPE_CIRRUS)
                        float2 cUV = baseUV; cUV.x *= 4.0; cloudNoise = fbm(cUV * 0.5, 3);
                    #elif defined(_CLOUDTYPE_ALTOCUMULUS)
                        cloudNoise = fbm(baseUV, 4) * fbm(baseUV * 0.2, 2);
                    #elif defined(_CLOUDTYPE_CUMULUS)
                        cloudNoise = saturate(fbm(baseUV * 0.5, 5) * 1.5 - 0.2);
                    #elif defined(_CLOUDTYPE_STRATUS)
                        cloudNoise = fbm(baseUV * 0.3, 3) * 0.8 + 0.2;
                    #elif defined(_CLOUDTYPE_NIMBUS)
                        cloudNoise = fbm(baseUV * 0.4, 6);
                    #else
                        cloudNoise = fbm(baseUV, 4);
                    #endif

                    float sharpness = lerp(0.2, 0.01, _CloudGranularity);
                    float cloudAlpha = smoothstep(1.0 - _CloudCoverage, 1.0 - _CloudCoverage + sharpness, cloudNoise);
                    cloudAlpha *= saturate(y * 10.0);
                    
                    // 4. Volumetric Shadowing (Fake depth)
                    float shadow = 0;
                    if (_CloudVolumetricScale > 0)
                    {
                        // Use the manual shadow direction property for artistic control
                        float2 shadowOffset = _CloudShadowDirection * _CloudShadowOffset;
                        float shadowNoise = 0;
                        
                        #if defined(_CLOUDTYPE_CIRRUS)
                            float2 sUV = (baseUV + shadowOffset); sUV.x *= 4.0; shadowNoise = fbm(sUV * 0.5, 3);
                        #elif defined(_CLOUDTYPE_ALTOCUMULUS)
                            shadowNoise = fbm(baseUV + shadowOffset, 4) * fbm((baseUV + shadowOffset) * 0.2, 2);
                        #elif defined(_CLOUDTYPE_CUMULUS)
                            shadowNoise = saturate(fbm((baseUV + shadowOffset) * 0.5, 5) * 1.5 - 0.2);
                        #elif defined(_CLOUDTYPE_STRATUS)
                            shadowNoise = fbm((baseUV + shadowOffset) * 0.3, 3) * 0.8 + 0.2;
                        #else
                            shadowNoise = fbm(baseUV + shadowOffset, 4);
                        #endif
                        
                        // Diff the noise to find "occlusion"
                        shadow = saturate(cloudNoise - shadowNoise) * _CloudVolumetricScale * 10.0;
                    }
                    
                    float3 finalCloudColor = lerp(_CloudColor.rgb, _CloudShadowColor.rgb, shadow);
                    
                    #if defined(_CLOUDTYPE_NIMBUS)
                        finalCloudColor *= 0.6; // Darker nimbus
                    #endif
                    
                    skyBase = lerp(skyBase, finalCloudColor, cloudAlpha * _CloudColor.a);
                }

                return float4(skyBase, 1.0);
            }
            ENDHLSL
        }
    }
}
