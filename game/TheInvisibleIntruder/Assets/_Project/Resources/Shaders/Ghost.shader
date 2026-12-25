// A lantern picture thrown on a wall: it only ever adds light.
Shader "Intruder/Ghost"
{
    Properties
    {
        _MainTex ("Picture", 2D) = "black" {}
        _Strength ("Strength", Float) = 1
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent" }
        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            Cull Off
            ZWrite Off
            Blend One OneMinusSrcColor
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            float _Strength;

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings Vert(float4 vertex : POSITION, float2 uv : TEXCOORD0)
            {
                Varyings output;
                output.position = TransformObjectToHClip(vertex.xyz);
                output.uv = uv;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half4 picture = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                return half4(picture.rgb * picture.a * _Strength, 1);
            }
            ENDHLSL
        }
    }
}
