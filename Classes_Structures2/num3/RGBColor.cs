using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classes_Structures2.num3
{
    public struct RGBColor
    {
        public int R;
        public int G;
        public int B;

        public RGBColor(int r, int g, int b)
        {
            R = r;
            G = g;
            B = b;
        }

        public string Hex()
        {
            string hexR = Convert.ToString(R, 16).ToUpper();
            string hexG = Convert.ToString(G, 16).ToUpper();
            string hexB = Convert.ToString(B, 16).ToUpper();

            if (hexR.Length == 1)
            {
                hexR = "0" + hexR;
            }

            if (hexG.Length == 1)
            {
                hexG = "0" + hexG;
            }

            if (hexB.Length == 1)
            {
                hexB = "0" + hexB;
            }

            return "#" + hexR + hexG + hexB;
        }

        public string HSL() 
        {
            // 1) делю RGB на 255
            double hslR = R / 255.0;
            double hslG = G / 255.0;
            double hslB = B / 255.0;

            // 2) ищу макс и мин
            double max = hslR;
            if (hslG > max)
            {
                max = hslG;
            }
            if (hslB > max)
            {
                max = hslB;
            }

            double min = hslR;
            if (hslG < min)
            {
                min = hslG;
            }
            if (hslB < min)
            {
                min = hslB;
            }

            // 3) L - lightness - яркость
            double L = (max + min) / 2 * 100;

            //  4) S - Saturation - насыщенность
            double S = 0;

            if (max != min)
            {
                if (L <= 50)
                {
                    S = ((max - min) / (max - min)) * 100;
                }
                else
                {
                    S = ((max - min) / (2 - max - min)) * 100;
                }
            }

            // 5) H - Hue - оттенок
            double H = 0;
            if (max != min)
            {
                if (max == hslR)
                {
                    H = (hslG - hslB) / (max - min);
                }

                else if (max == hslG)
                {
                    H = 2 + (hslB - hslR) / (max - min);
                }
                else if (max == hslB)
                {
                    H = 4 + (hslR - hslG) / (max - min);
                }

                H *= 60;
                if (H < 0)
                {
                    H += 360;
                }
            }
            return $"H: {(int)H}°, S: {(int)S}%, L: {(int)L}%";
        }


        public string CMYK()
        {
            // 1) делю RGB на 255
            double cmykR = R / 255.0;
            double cmykG = G / 255.0;
            double cmykB = B / 255.0;

            // 2) ищу макс 
            double max = cmykR;
            if (cmykG > max)
            {
                max = cmykG;
            }
            if (cmykB > max)
            {
                max = cmykB;
            }

            //  3) вычисляю чёрный
             double k = 1 - max;

            //  4) голубой, магента, жёлтый
            double c, m, y;

            if (k == 1)
            {
                c = 0; m = 0; y = 0;
            }
            else
            {
                c = (1 - cmykR - k) / (1 - k);
                m = (1 - cmykG - k) / (1 - k);
                y = (1 - cmykB - k) / (1 - k);
            }

            return $"C: {(int)(c * 100)}%, M: {(int)(m * 100)}%, Y:{(int)(y * 100)}%, K: {(int)(k * 100)}%";
        }
    }
}


                             // прикольное задание )