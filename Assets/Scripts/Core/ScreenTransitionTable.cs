namespace OazukeDog.Core
{
    public static class ScreenTransitionTable
    {
        public static bool TryGetNext(
            ScreenId current,
            Input.SwipeDirection direction,
            bool titleOverlayVisible,
            out ScreenId next)
        {
            next = current;

            if (titleOverlayVisible && direction != Input.SwipeDirection.Up)
            {
                return false;
            }

            if (current == ScreenId.Title && direction == Input.SwipeDirection.Up)
            {
                next = ScreenId.CharacterSelect;
                return true;
            }

            if (current == ScreenId.CharacterSelect && direction == Input.SwipeDirection.Up)
            {
                next = ScreenId.Game;
                return true;
            }

            if (current == ScreenId.Result && direction == Input.SwipeDirection.Up)
            {
                next = ScreenId.Title;
                return true;
            }

            return false;
        }
    }
}
