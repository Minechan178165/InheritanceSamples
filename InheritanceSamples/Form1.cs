namespace InheritanceSamples
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonAnimal_Click(object sender, EventArgs e)
        {
            Animal animal = new Animal();

            animal.Color = "茶色";
            animal.Smell = "甘い";
            animal.Flavor = "チョコレート";
            string sing = animal.Sing();

            textBoxAnimalColor.Text = animal.Color;
            textBoxAnimalSmell.Text = animal.Smell;
            textBoxAnimalFlavor.Text = animal.Flavor;
            textBoxSing.Text = sing;
        }

        private void buttonCat_Click(object sender, EventArgs e)
        {
            Cat cat = new Cat();

            cat.Color = "黒";
            cat.Smell = "バニラ";
            cat.Flavor = "バニラ";
            cat.Ear = "三角";
            string sing = cat.CatSing();

            textBoxCatColor.Text = cat.Color;
            textBoxCatSmell.Text = cat.Smell;
            textBoxCatFlavor.Text = cat.Flavor;
            textBoxCatEar.Text = cat.Ear;
            textBoxCatSing.Text = sing;

        }
    }
}
