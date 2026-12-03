// Full-screen UI overlay: scanlines, a slow rolling band and a dark vignette.
Shader "Skill Check/CRT Overlay"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _Lines ("Scanline Count", Float) = 270
        _LineStrength ("Scanline Strength", Range(0, 1)) = 0.14
        _BandStrength ("Rolling Band Strength", Range(0, 1)) = 0.05
        _Vignette ("Vignette Strength", Range(0, 1)) = 0.55
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off ZWrite Off ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float _Lines, _LineStrength, _BandStrength, _Vignette;

            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };

            v2f vert (appdata_base v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float scan = (0.5 + 0.5 * sin(i.uv.y * _Lines * 6.2831853)) * _LineStrength;
                float band = smoothstep(0.85, 1.0, frac(i.uv.y + _Time.y * 0.12)) * _BandStrength;
                float2 d = i.uv - 0.5;
                float vignette = smoothstep(0.2, 0.75, dot(d, d) * 2.0) * _Vignette;
                return fixed4(0.04, 0.0, 0.1, saturate(scan + band + vignette));
            }
            ENDCG
        }
    }
}
