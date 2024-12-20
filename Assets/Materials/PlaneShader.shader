Shader "Custom/PlaneShader"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (1,1,1,1)
        _DesignColor ("Design Color", Color) = (1,1,1,1)
        _MainTex ("Texture", 2D) = "white" {}
        _Roughness ("Roughness", Range(0,1)) = 0.5
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200

        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows

        struct Input
        {
            float2 uv_MainTex;
        };

        sampler2D _MainTex;
        float4 _BaseColor;
        float4 _DesignColor;
        float _Roughness;

        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            fixed4 tex = tex2D(_MainTex, IN.uv_MainTex);
            o.Albedo = tex.rgb * lerp(_BaseColor.rgb, _DesignColor.rgb, 0.5);

            // Calculate smoothness from roughness
            o.Smoothness = 1.0 - _Roughness;
            o.Metallic = 0.0; // Assuming non-metallic surface
        }
        ENDCG
    }
    FallBack "Diffuse"
}
