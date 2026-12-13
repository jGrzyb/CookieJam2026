Shader"Custom/NewUnlitUniversalRenderPipelineShader"
{
    Properties
    {
        [MainColor] _BaseColor("Base Color", Color) = (1, 1, 1, 1)
        [MainTexture] _BaseMap("Base Map", 2D) = "white" {}
        _orgin("WaveOgrin", vector) = (1,1,1,1)
        _sound("Sound", float) = 1
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float4 _BaseMap_ST;
float4 _orgin;
float _sound;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
{
    float r = length(IN.uv - float2(_orgin.x, _orgin.y));
    float addi = _sound * max(sin(r + _Time.y * 2.0)-0.9,0.0);
    
    float2 uv2 = 0.5 * (IN.uv - float2(_orgin.x, _orgin.y)) * (1.0 + addi) + float2(_orgin.x, _orgin.y);
    
    half4 color = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uv2) * _BaseColor;
    return color;
}
            ENDHLSL
        }
    }
}
