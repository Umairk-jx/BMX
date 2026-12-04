Shader "Custom/RGB Terrain Blend URP"
{
 Properties
 {
  [NoScaleOffset] _SplatMap ("RGB Splat Map", 2D) = "white" {}
  _GrassTex ("Red - Grass", 2D) = "white" {}
  _TrackTex ("Green - Track", 2D) = "white" {}
  _GroundTex ("Blue - Secondary Ground", 2D) = "white" {}
 }
 SubShader
 {
  Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
  Pass
  {
   Name "ForwardLit"
   Tags { "LightMode"="UniversalForwardOnly" }
   HLSLPROGRAM
   #pragma target 3.0
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
   #pragma multi_compile_fragment _ _SHADOWS_SOFT
   #pragma multi_compile_fog
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
   TEXTURE2D(_SplatMap); SAMPLER(sampler_SplatMap);
   TEXTURE2D(_GrassTex); SAMPLER(sampler_GrassTex);
   TEXTURE2D(_TrackTex); SAMPLER(sampler_TrackTex);
   TEXTURE2D(_GroundTex); SAMPLER(sampler_GroundTex);
   CBUFFER_START(UnityPerMaterial)
    float4 _GrassTex_ST, _TrackTex_ST, _GroundTex_ST;
   CBUFFER_END
   struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; };
   struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; float3 normalWS : TEXCOORD1; float3 positionWS : TEXCOORD2; half fog : TEXCOORD3; float4 screenPos : TEXCOORD4; };
   Varyings vert(Attributes v)
   {
    Varyings o;
    VertexPositionInputs p = GetVertexPositionInputs(v.positionOS.xyz);
    o.positionCS = p.positionCS; o.positionWS = p.positionWS;
    o.normalWS = TransformObjectToWorldNormal(v.normalOS);
    o.uv = v.uv; o.fog = ComputeFogFactor(p.positionCS.z);
    o.screenPos = ComputeScreenPos(p.positionCS);
    return o;
   }
   half4 frag(Varyings i) : SV_Target
   {
    half3 w = saturate(SAMPLE_TEXTURE2D(_SplatMap,sampler_SplatMap,i.uv).rgb);
    half sum = w.r+w.g+w.b;
    w = sum > 0.001 ? w/sum : half3(1,0,0);
    half3 albedo = SAMPLE_TEXTURE2D(_GrassTex,sampler_GrassTex,TRANSFORM_TEX(i.uv,_GrassTex)).rgb*w.r
      + SAMPLE_TEXTURE2D(_TrackTex,sampler_TrackTex,TRANSFORM_TEX(i.uv,_TrackTex)).rgb*w.g
      + SAMPLE_TEXTURE2D(_GroundTex,sampler_GroundTex,TRANSFORM_TEX(i.uv,_GroundTex)).rgb*w.b;
    half3 n = normalize(i.normalWS);
    #if defined(_MAIN_LIGHT_SHADOWS_SCREEN)
     float4 shadowCoord = i.screenPos;
    #else
     float4 shadowCoord = TransformWorldToShadowCoord(i.positionWS);
    #endif
    Light light = GetMainLight(shadowCoord);
    half3 illumination = max(SampleSH(n),0) + light.color * saturate(dot(n,light.direction)) * light.distanceAttenuation * light.shadowAttenuation;
    return half4(MixFog(albedo*illumination,i.fog),1);
   }
   ENDHLSL
  }
  UsePass "Universal Render Pipeline/Lit/ShadowCaster"
  UsePass "Universal Render Pipeline/Lit/DepthOnly"
 }
 FallBack Off
}
