namespace AquaMod
{
    public static class HybridRole
    {
        public const string Name = "Híbrido";

        public static readonly string[] Abilities =
        {
            "Viper",
            "Shapeshifter",
            "Phantom"
        };

        public static bool HasAbility(string ability)
        {
            foreach (string item in Abilities)
            {
                if (item == ability)
                    return true;
            }

            return false;
        }
    }
}
