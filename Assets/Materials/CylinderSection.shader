Shader "Custom/CylinderSection"
{
    Properties
    {
        _Color ("Color", Color) = (1,1,1,1)
        _Radius ("Cylinder Radius", Float) = 1.0
        _StartAngle ("Start Angle (degrees)", Float) = 0.0
        _EndAngle ("End Angle (degrees)", Float) = 90.0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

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
                float3 worldPos : TEXCOORD1; // Pass world position to fragment shader
            };

            fixed4 _Color;
            float _Radius;
            float _StartAngle;
            float _EndAngle;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz; // Calculate world position
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float3 cylinderCenter = unity_ObjectToWorld._m03_m13_m23;
                // Calculate angle in world space relative to cylinder's center
                float2 planarPos = i.worldPos.xz - cylinderCenter.xz; // Assuming cylinder is aligned with Y-axis
                float angleRad = atan2(planarPos.x, planarPos.y); // Angle in radians

                // Convert to degrees and normalize to 0-360 range
                float angleDeg = angleRad * (180.0 / 3.14159265359);
                if (angleDeg < 0) angleDeg += 360;

                // Convert input angles to normalized range (e.g., 0 to 360)
                float normalizedStartAngle = fmod(_StartAngle, 360.0);
                float normalizedEndAngle = fmod(_EndAngle, 360.0);

                // Handle cases where end angle is less than start angle (e.g., 270 to 90 degrees)
                bool outsideAngleRange = false;
                if (normalizedStartAngle <= normalizedEndAngle)
                {
                    outsideAngleRange = (angleDeg < normalizedStartAngle || angleDeg > normalizedEndAngle);
                }
                else // Wraps around 0/360
                {
                    outsideAngleRange = (angleDeg < normalizedStartAngle && angleDeg > normalizedEndAngle);
                }

                // Discard pixels outside the defined angle range
                if (outsideAngleRange)
                {
                    discard;
                }

                // Discard pixels outside the defined radius (if it's a hollow section)
                float distFromCenter = length(planarPos);
                if (distFromCenter > _Radius ||
                    distFromCenter < _Radius - 0.2 && normalizedStartAngle <= normalizedEndAngle && angleDeg > normalizedStartAngle + 2 && angleDeg < normalizedEndAngle - 2 ||
                    distFromCenter < _Radius - 0.2 && normalizedStartAngle > normalizedEndAngle && angleDeg < normalizedStartAngle - 2 && angleDeg > normalizedEndAngle + 2)
                {
                    discard;
                }


                return _Color;
            }
            ENDCG
        }
    }
}