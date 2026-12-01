namespace OazukeDog.Characters
{
    public sealed class CharacterSelectionModel
    {
        public CharacterSelectionModel(int characterCount, int initialIndex = 0)
        {
            CharacterCount = characterCount;
            SelectedIndex = Wrap(initialIndex);
        }

        public int CharacterCount { get; }
        public int SelectedIndex { get; private set; }

        public bool CanSelect => CharacterCount > 0;

        public bool Move(int offset)
        {
            if (!CanSelect)
            {
                return false;
            }

            int nextIndex = Wrap(SelectedIndex + offset);
            if (nextIndex == SelectedIndex)
            {
                return false;
            }

            SelectedIndex = nextIndex;
            return true;
        }

        public int Peek(int offset)
        {
            return CanSelect ? Wrap(SelectedIndex + offset) : -1;
        }

        private int Wrap(int index)
        {
            if (!CanSelect)
            {
                return -1;
            }

            int wrapped = index % CharacterCount;
            return wrapped < 0 ? wrapped + CharacterCount : wrapped;
        }
    }
}
