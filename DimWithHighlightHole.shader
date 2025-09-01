Shader "UI/DimWithHighlightHole"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Dim Color", Color) = (0,0,0,0.7)
        _Center ("Highlight Center (UV)", Vector) = (0.5,0.5,0,0)
        _Radius ("Highlight Radius", Float) = 0.1
        _Aspect ("Aspect Ratio (W/H)", Float) = 1.0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            fixed4 _Color;
            float2 _Center;
            float _Radius;
            float _Aspect;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float2 delta = i.uv - _Center;
                delta.x *= _Aspect; // 校正宽高比以保持圆形
                float dist = length(delta);
                fixed4 col = _Color;
                if (dist < _Radius) col.a = 0; // Transparent hole
                return col;
            }
            ENDCG
        }
    }
}