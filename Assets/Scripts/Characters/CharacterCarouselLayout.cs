using UnityEngine;

namespace OazukeDog.Characters
{
    public static class CharacterCarouselLayout
    {
        public static Vector2 Position(
            int slotIndex,
            int selectedIndex,
            int count,
            float radiusX,
            float radiusY)
        {
            if (count <= 0)
            {
                return Vector2.zero;
            }

            float angle = (slotIndex - selectedIndex) * (Mathf.PI * 2f / count);
            return new Vector2(
                Mathf.Sin(angle) * radiusX,
                -Mathf.Cos(angle) * radiusY);
        }

        public static float Depth(
            int slotIndex,
            int selectedIndex,
            int count)
        {
            if (count <= 0)
            {
                return 0f;
            }

            float angle = (slotIndex - selectedIndex) * (Mathf.PI * 2f / count);
            return Mathf.Cos(angle);
        }
    }
}
