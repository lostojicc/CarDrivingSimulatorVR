Shader "Custom/PlaneTexture"
{
    Properties
    {
        _MainTex ("Albedo", 2D) = "white" {}
        _MaskTex ("Mask (Black/White)", 2D) = "white" {}
        _Color ("Color Tint", Color) = (1,1,1,1)

        _Cutoff ("Mask Cutoff", Range(0,1)) = 0.5
        _Smoothness ("Smoothness", Range(0,1)) = 0.5
        _Metallic ("Metallic", Range(0,1)) = 0
    }

    SubShader
    {
        // Izbacili smo AlphaTest iz tagova jer clip() radi posao preciznije
        Tags { "Queue"="Geometry" "RenderType"="Opaque" }
        LOD 300

        // Isključujemo rendereovanje obe strane ako želiš da se vidi unutrašnjost (opciono)
        // Cull Off 

        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows addshadow
        #pragma target 3.0

        sampler2D _MainTex;
        sampler2D _MaskTex;
        fixed4 _Color;
        half _Smoothness;
        half _Metallic;
        fixed _Cutoff;

        struct Input
        {
            float2 uv_MainTex;
            float2 uv_MaskTex;
        };

        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            fixed mask = tex2D(_MaskTex, IN.uv_MaskTex).r;

            // KLJUČNA STVAR: clip izbacuje piksel iz rendera
            // Ako je (mask - _Cutoff) manje od 0, piksel se uopšte ne crta
            clip(mask - _Cutoff);

            fixed4 col = tex2D(_MainTex, IN.uv_MainTex) * _Color;

            o.Albedo = col.rgb;
            o.Metallic = _Metallic;
            o.Smoothness = _Smoothness;
            o.Alpha = 1.0; // Pošto smo uradili clip, ostatak je potpuno neproziran
        }
        ENDCG
    }

    FallBack "Diffuse"
}