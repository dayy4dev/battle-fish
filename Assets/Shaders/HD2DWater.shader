Shader "Custom/HD2DWater"
{
    Properties
    {
        [Header(Colors and Depth)]
        _ShallowColor ("Shallow Color", Color) = (0.25, 0.78, 0.85, 0.7)
        _DeepColor ("Deep Color", Color) = (0.04, 0.22, 0.42, 0.95)
        _DepthMaxDistance ("Depth Max Distance", Float) = 3.5

        [Header(Shoreline Foam)]
        _FoamColor ("Foam Color", Color) = (0.95, 0.98, 1.0, 1.0)
        _FoamDistance ("Foam Distance", Float) = 0.6
        _FoamCutoff ("Foam Cutoff", Range(0, 1)) = 0.5
        _FoamSpeed ("Foam Wave Speed", Float) = 2.0

        [Header(Ripples and Normal Map)]
        _NormalMap ("Water Normal Map", 2D) = "bump" {}
        _NormalStrength ("Normal Strength", Range(0, 2)) = 0.6
        _RippleScale ("Ripple Scale", Float) = 1.0
        _ScrollSpeedA ("Scroll Speed Layer A (XY)", Vector) = (0.04, 0.03, 0, 0)
        _ScrollSpeedB ("Scroll Speed Layer B (XY)", Vector) = (-0.03, 0.05, 0, 0)

        [Header(Lighting and Waves)]
        _SpecularColor ("Specular Color", Color) = (1, 0.96, 0.88, 1)
        _Smoothness ("Smoothness", Range(1, 256)) = 96.0
        _FresnelPower ("Fresnel Power", Range(0.5, 8)) = 3.5
        _WaveAmplitude ("Vertex Wave Height", Float) = 0.05
        _WaveFrequency ("Vertex Wave Frequency", Float) = 1.5
    }

    SubShader
    {
        Tags 
        { 
            "RenderType" = "Transparent" 
            "Queue" = "Transparent" 
            "RenderPipeline" = "UniversalPipeline" 
        }

        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Back

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float4 tangentOS  : TANGENT;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS  : SV_POSITION;
                float2 uv          : TEXCOORD0;
                float3 positionWS  : TEXCOORD1;
                float3 normalWS    : TEXCOORD2;
                float3 tangentWS   : TEXCOORD3;
                float3 bitangentWS : TEXCOORD4;
                float4 screenPos   : TEXCOORD5;
            };

            TEXTURE2D(_NormalMap);
            SAMPLER(sampler_NormalMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _ShallowColor;
                float4 _DeepColor;
                float  _DepthMaxDistance;

                float4 _FoamColor;
                float  _FoamDistance;
                float  _FoamCutoff;
                float  _FoamSpeed;

                float4 _NormalMap_ST;
                float  _NormalStrength;
                float  _RippleScale;
                float4 _ScrollSpeedA;
                float4 _ScrollSpeedB;

                float4 _SpecularColor;
                float  _Smoothness;
                float  _FresnelPower;
                float  _WaveAmplitude;
                float  _WaveFrequency;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;

                // Gelombang vertikal halus pada mesh air
                float3 posOS = IN.positionOS.xyz;
                float wave = sin(_Time.y * _WaveFrequency + posOS.x * 2.0 + posOS.z * 1.5) * _WaveAmplitude;
                posOS.y += wave;

                VertexPositionInputs posInputs = GetVertexPositionInputs(posOS);
                VertexNormalInputs normInputs = GetVertexNormalInputs(IN.normalOS, IN.tangentOS);

                OUT.positionCS  = posInputs.positionCS;
                OUT.positionWS  = posInputs.positionWS;
                OUT.normalWS    = normInputs.normalWS;
                OUT.tangentWS   = normInputs.tangentWS;
                OUT.bitangentWS = normInputs.bitangentWS;
                OUT.uv          = TRANSFORM_TEX(IN.uv, _NormalMap);
                OUT.screenPos   = ComputeScreenPos(OUT.positionCS);

                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                // 1. Hitung Depth Fade (perbedaan kedalaman air dengan objek di bawahnya)
                float2 screenUV = IN.screenPos.xy / IN.screenPos.w;
                float rawSceneDepth = SampleSceneDepth(screenUV);
                float sceneEyeDepth = LinearEyeDepth(rawSceneDepth, _ZBufferParams);
                float surfaceEyeDepth = LinearEyeDepth(IN.positionCS.z, _ZBufferParams);
                float depthDiff = max(0.0, sceneEyeDepth - surfaceEyeDepth);

                float depthFactor = saturate(depthDiff / max(0.001, _DepthMaxDistance));
                half4 waterColor = lerp(_ShallowColor, _DeepColor, depthFactor);

                // 2. Dual Scrolling Normal Maps untuk riak air
                float2 uvA = IN.uv * _RippleScale + _Time.y * _ScrollSpeedA.xy;
                float2 uvB = IN.uv * (_RippleScale * 1.35) + _Time.y * _ScrollSpeedB.xy;

                float3 normalA = UnpackNormalScale(SAMPLE_TEXTURE2D(_NormalMap, sampler_NormalMap, uvA), _NormalStrength);
                float3 normalB = UnpackNormalScale(SAMPLE_TEXTURE2D(_NormalMap, sampler_NormalMap, uvB), _NormalStrength);
                float3 normalTS = normalize(float3(normalA.xy + normalB.xy, normalA.z * normalB.z));

                float3x3 tbn = float3x3(normalize(IN.tangentWS), normalize(IN.bitangentWS), normalize(IN.normalWS));
                float3 normalWS = normalize(mul(normalTS, tbn));

                // 3. Shoreline Foam (Busa di tepi daratan/batu)
                float foamWave = sin(depthDiff * 12.0 - _Time.y * _FoamSpeed + normalTS.x * 4.0) * 0.5 + 0.5;
                float foamMask = 1.0 - saturate(depthDiff / max(0.001, _FoamDistance));
                float foam = step(_FoamCutoff, foamMask * (0.65 + foamWave * 0.55));

                // 4. Pencahayaan (Specular Matahari + Fresnel)
                Light mainLight = GetMainLight();
                float3 viewDirWS = normalize(GetWorldSpaceViewDir(IN.positionWS));
                float3 halfDir = normalize(mainLight.direction + viewDirWS);

                float NdotH = saturate(dot(normalWS, halfDir));
                float specular = pow(NdotH, _Smoothness);
                float fresnel = pow(1.0 - saturate(dot(normalWS, viewDirWS)), _FresnelPower);

                // 5. Gabungkan semua lapisan warna
                half3 finalRGB = waterColor.rgb;
                finalRGB += fresnel * _ShallowColor.rgb * 0.35;
                finalRGB += specular * _SpecularColor.rgb * mainLight.color;
                finalRGB = lerp(finalRGB, _FoamColor.rgb, foam * _FoamColor.a);

                half finalAlpha = saturate(waterColor.a + foam * 0.5 + fresnel * 0.25);

                return half4(finalRGB, finalAlpha);
            }
            ENDHLSL
        }
    }
}