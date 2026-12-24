// Lights a real-time character with the same lamps that lit the pre-rendered room.
Shader "Intruder/Character"
{
    Properties
    {
        _MainTex ("Colour", 2D) = "white" {}
        _Relief ("Surface relief", 2D) = "bump" {}
        _ReliefStrength ("Relief strength", Range(0, 1)) = 0
        _Tint ("Tint", Color) = (1, 1, 1, 1)
        _Cutoff ("Alpha cutoff", Range(0, 1)) = 0
        _Skin ("Skin softness", Range(0, 1)) = 0
        _Gloss ("Gloss", Range(0, 1)) = 0.2
        _Brightness ("Brightness", Range(0, 1)) = 1
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "TransparentCutout" "Queue" = "AlphaTest" }
        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            Cull Off
            AlphaToMask On
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            TEXTURE2D(_Relief);
            SAMPLER(sampler_Relief);
            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float4 _Tint;
                float _ReliefStrength;
                float _Cutoff;
                float _Skin;
                float _Gloss;
                float _Brightness;
            CBUFFER_END
            float4 _RoomLampPosition[4];
            float4 _RoomLampColour[4];
            float4 _RoomAmbientTop;
            float4 _RoomAmbientBottom;

            struct Attributes
            {
                float4 position : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 world : TEXCOORD1;
                float3 normal : TEXCOORD2;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.world = TransformObjectToWorld(input.position.xyz);
                output.position = TransformWorldToHClip(output.world);
                output.normal = TransformObjectToWorldNormal(input.normal);
                output.uv = input.uv;
                return output;
            }

            half4 Frag(Varyings input, bool front : SV_IsFrontFace) : SV_Target
            {
                half4 surface = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv) * _Tint;
                float alpha = 1;
                if (_Cutoff > 0)
                {
                    alpha = saturate((surface.a - _Cutoff) / max(fwidth(surface.a), 0.0001) + 0.5);
                    clip(alpha - 0.02);
                }

                float3 normal = normalize(input.normal) * (front ? 1 : -1);
                if (_ReliefStrength > 0)
                {
                    float3 bump = UnpackNormal(SAMPLE_TEXTURE2D(_Relief, sampler_Relief, input.uv));
                    float3 dx = ddx(input.world);
                    float3 dy = ddy(input.world);
                    float2 ux = ddx(input.uv);
                    float2 uy = ddy(input.uv);
                    float3 across = cross(dy, normal);
                    float3 up = cross(normal, dx);
                    float3 tangent = across * ux.x + up * uy.x;
                    float3 bitangent = across * ux.y + up * uy.y;
                    float size = rsqrt(max(max(dot(tangent, tangent), dot(bitangent, bitangent)), 1e-20));
                    normal = normalize(normal * bump.z + (tangent * bump.x + bitangent * bump.y) * size * _ReliefStrength);
                }

                float3 view = normalize(_WorldSpaceCameraPos - input.world);
                half3 diffuse = lerp(_RoomAmbientBottom.rgb, _RoomAmbientTop.rgb, normal.y * 0.5 + 0.5);
                half3 shine = 0;
                for (int i = 0; i < 4; i++)
                {
                    float3 offset = _RoomLampPosition[i].xyz - input.world;
                    float3 toLamp = normalize(offset);
                    half3 lamp = _RoomLampColour[i].rgb / (0.35 + dot(offset, offset));
                    float facing = dot(normal, toLamp);
                    half3 wrap = lerp(0.08, half3(0.42, 0.24, 0.18), _Skin);
                    half3 lit = saturate((facing + wrap) / (1 + wrap));
                    diffuse += lamp * lit * lit;
                    float highlight = pow(saturate(dot(normal, normalize(toLamp + view))), lerp(10, 160, _Gloss));
                    shine += lamp * highlight * saturate(facing * 4) * lerp(0.05, 0.7, _Gloss);
                }

                float rim = pow(1 - saturate(dot(normal, view)), 4);
                diffuse += _RoomAmbientTop.rgb * rim * 0.5;
                half3 colour = surface.rgb * diffuse + shine;
                colour = colour * (1 + colour * 0.12) / (1 + colour * 0.42);
                return half4(colour * _Brightness, alpha);
            }
            ENDHLSL
        }
    }
}
