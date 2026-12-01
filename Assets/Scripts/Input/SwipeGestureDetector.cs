using UnityEngine;

namespace OazukeDog.Input
{
    public static class SwipeGestureDetector
    {
        public static bool TryDetect(
            Vector2 start,
            Vector2 end,
            float duration,
            float minimumDistance,
            float maximumDuration,
            out SwipeDirection direction)
        {
            Vector2 delta = end - start;
            direction = SwipeDirection.None;

            if (duration < 0f || duration > maximumDuration || delta.magnitude < minimumDistance)
            {
                return false;
            }

            if (Mathf.Abs(delta.x) >= Mathf.Abs(delta.y))
            {
                direction = delta.x >= 0f ? SwipeDirection.Right : SwipeDirection.Left;
            }
            else
            {
                direction = delta.y >= 0f ? SwipeDirection.Up : SwipeDirection.Down;
            }

            return true;
        }
    }
}
