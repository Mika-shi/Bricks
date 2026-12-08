using System;
using UnityEngine;

namespace BrickChill
{
    public enum BrickColor
    {
        Red,
        Yellow,
        Blue,
        White,
        Black,
        Orange,
        Lime,
        LightGrey,
        DarkGrey,
        Cyan
    }

    public enum BrickShape
    {
        Brick,
        Plate,
        Tile,
        Slope,
        RoundPlate,
        EyeBrick
    }

    [Serializable]
    public struct BrickSpec : IEquatable<BrickSpec>
    {
        public BrickShape shape;
        public int sizeX;
        public int sizeZ;
        public int heightPlates;
        public BrickColor color;

        public BrickSpec(BrickShape shape, int sizeX, int sizeZ, int heightPlates, BrickColor color)
        {
            this.shape = shape;
            this.sizeX = sizeX;
            this.sizeZ = sizeZ;
            this.heightPlates = heightPlates;
            this.color = color;
        }

        public string GetDisplayName()
        {
            string shapeRu = shape switch
            {
                BrickShape.Brick => "Кубик",
                BrickShape.Plate => "Пластина",
                BrickShape.Tile => "Гладкий тайл",
                BrickShape.Slope => "Скос",
                BrickShape.RoundPlate => "Круглая пластина",
                BrickShape.EyeBrick => "Кубик с глазом",
                _ => "Деталь"
            };
            return $"{shapeRu} {sizeX}×{sizeZ}";
        }

        public bool Equals(BrickSpec other)
        {
            return shape == other.shape &&
                   sizeX == other.sizeX &&
                   sizeZ == other.sizeZ &&
                   heightPlates == other.heightPlates &&
                   color == other.color;
        }

        public override bool Equals(object obj) => obj is BrickSpec other && Equals(other);

        public override int GetHashCode() => HashCode.Combine((int)shape, sizeX, sizeZ, heightPlates, (int)color);
    }

    public static class BrickConstants
    {
        public const float StudSize = 0.8f;
        public const float PlateHeight = 0.32f;
        public const float BrickHeight = PlateHeight * 3f;
        public const float StudRadius = 0.24f;
        public const float StudHeight = 0.17f;
        public const float SeamGap = 0.008f;

        public const int BaseplateStuds = 10;

        public static Color ToUnityColor(BrickColor c)
        {
            return c switch
            {
                BrickColor.Red => new Color(0.79f, 0.09f, 0.08f),
                BrickColor.Yellow => new Color(0.98f, 0.84f, 0.06f),
                BrickColor.Blue => new Color(0.05f, 0.35f, 0.72f),
                BrickColor.White => new Color(0.94f, 0.94f, 0.92f),
                BrickColor.Black => new Color(0.11f, 0.11f, 0.13f),
                BrickColor.Orange => new Color(0.94f, 0.27f, 0.02f),
                BrickColor.Lime => new Color(0.45f, 0.76f, 0.16f),
                BrickColor.LightGrey => new Color(0.64f, 0.66f, 0.68f),
                BrickColor.DarkGrey => new Color(0.32f, 0.34f, 0.37f),
                BrickColor.Cyan => new Color(0.16f, 0.68f, 0.85f),
                _ => Color.white
            };
        }

        public static string ToColorNameRu(BrickColor c)
        {
            return c switch
            {
                BrickColor.Red => "Красный",
                BrickColor.Yellow => "Жёлтый",
                BrickColor.Blue => "Синий",
                BrickColor.White => "Белый",
                BrickColor.Black => "Чёрный",
                BrickColor.Orange => "Оранжевый",
                BrickColor.Lime => "Салатовый",
                BrickColor.LightGrey => "Светло-серый",
                BrickColor.DarkGrey => "Тёмно-серый",
                BrickColor.Cyan => "Голубой",
                _ => "Цветной"
            };
        }

        public static void GetRotatedSize(int sizeX, int sizeZ, int rotSteps, out int rotX, out int rotZ)
        {
            rotSteps = ((rotSteps % 4) + 4) % 4;
            if (rotSteps % 2 == 0)
            {
                rotX = sizeX;
                rotZ = sizeZ;
            }
            else
            {
                rotX = sizeZ;
                rotZ = sizeX;
            }
        }

        public static void RotateCell(int ix, int iz, int sizeX, int sizeZ, int rotSteps, out int rx, out int rz)
        {
            rotSteps = ((rotSteps % 4) + 4) % 4;
            GetRotatedSize(sizeX, sizeZ, rotSteps, out int rotX, out int rotZ);

            float cx = (ix + 0.5f) - sizeX * 0.5f;
            float cz = (iz + 0.5f) - sizeZ * 0.5f;

            float rcx, rcz;
            switch (rotSteps)
            {
                case 1:
                    rcx = cz;
                    rcz = -cx;
                    break;
                case 2:
                    rcx = -cx;
                    rcz = -cz;
                    break;
                case 3:
                    rcx = -cz;
                    rcz = cx;
                    break;
                default:
                    rcx = cx;
                    rcz = cz;
                    break;
            }

            rx = Mathf.RoundToInt(rcx + rotX * 0.5f - 0.5f);
            rz = Mathf.RoundToInt(rcz + rotZ * 0.5f - 0.5f);
        }

        public static bool HasTopStudAtLocalCell(BrickSpec spec, int ix, int iz)
        {
            if (spec.shape == BrickShape.Tile)
                return false;
            if (spec.shape == BrickShape.Slope)
                return iz == 0;
            return true;
        }
    }
}
