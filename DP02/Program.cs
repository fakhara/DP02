namespace DP02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ICharacter fighter = new BasicFighter();
            Console.WriteLine(fighter.GetDescription());
            Console.WriteLine($"Försvar: {fighter.GetDefense()}");

            fighter = new Helmet(fighter);
            Console.WriteLine(fighter.GetDescription());
            Console.WriteLine($"Försvar: {fighter.GetDefense()}");

            fighter = new Shield(fighter);
            Console.WriteLine(fighter.GetDescription());
            Console.WriteLine($"Försvar: {fighter.GetDefense()}");
        }

        public interface ICharacter
        {
            string GetDescription();
            int GetDefense();
        }

        public class BasicFighter : ICharacter
        {
            public string GetDescription() => "Stridare";
            public int GetDefense() => 10;
        }

        public abstract class AddEquipment : ICharacter
        {
            // Ordet 'protected' betyder att fältet _character är:
            // 🔒 privat för alla andra klasser
            // 🔓 synligt för alla subklasser(arv)
            // I det här fallet vill vi att alla utrustningsklasser
            // (som Helmet, Shield) ska ha tillgång till _character,
            // eftersom de behöver anropa dess GetDescription()
            // och GetDefense().
            // Men vi vill inte att kod utanför EquipmentDecorator
            // eller dess barnklasser ska kunna ändra det direkt.
            protected ICharacter _character;

            public AddEquipment(ICharacter character)
            {
                _character = character;
            }

            public abstract string GetDescription();
            public abstract int GetDefense();
        }

        public class Helmet : AddEquipment
        {
            public Helmet(ICharacter character) : base(character) { }

            public override string GetDescription() => _character.GetDescription() + " + Hjälm";
            public override int GetDefense() => _character.GetDefense() + 5;
        }

        public class Shield : AddEquipment
        {
            public Shield(ICharacter character) : base(character) { }

            public override string GetDescription() => _character.GetDescription() + " + Sköld";
            public override int GetDefense() => _character.GetDefense() + 8;
        }
    }
}
//Decorator Pattern.
//Låter dig dynamiskt lägga till funktionalitet till ett objekt utan att
//ändra dess grundläggande klass. Man “dekorerar” objektet med nya beteenden.