Shader"Custom/NewUnlitUniversalRenderPipelineShader"
{
    Properties
    {
        [MainColor] _BaseColor("Base Color", Color) = (1, 1, 1, 1)
        [MainTexture] _BaseMap("Base Map", 2D) = "white" {}
        _orgin("WaveOgrin", vector) = (1,1,1,1)
        _sound("Sound", float) = 1
        _res_x("Resolution X",int) = 160
        _res_y("Resolution X",int) = 90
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
            SAMPLER(sampler_point_repeat);

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float4 _BaseMap_ST;
float4 _orgin;
float _sound;
int _res_x;
int _res_y;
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
    int2 uvi = int2(IN.uv.x * _res_x, IN.uv.y * _res_y);
    float2 uv = float2(float(uvi.x) / float(_res_x), float(uvi.y) / float(_res_y));
    
    float r = length(uv - float2(_orgin.x, _orgin.y));
    float addi = _sound * max(sin(r + _Time.y * 2.0)-0.9,0.0);
    
    float2 uv2 = 0.5 * (uv - float2(_orgin.x, _orgin.y)) * (1.0 + addi) + float2(_orgin.x, _orgin.y);
    
    half4 color = SAMPLE_TEXTURE2D(_BaseMap, sampler_point_repeat, uv2) * _BaseColor;
    return color;
}
            ENDHLSL
        }
    }
}
