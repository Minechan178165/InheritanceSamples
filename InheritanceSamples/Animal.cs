using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InheritanceSamples
{
    internal class Animal
    {
        //　すべての動物クッキーに共通している値を定義します。

        //　色のプロパティ
        public string Color { get; set; }

        //　匂いのプロパティ
        public string Smell { get; set; }

        //　味のプロパティ
        public string Flavor { get; set; }  


        //　動物の鳴き声
        public string Sing()
        {
                       return "･･･";
        }
    }

    // CatクラスはAnimalクラスを継承します。
    internal class Cat:Animal
    {
        //　Animalクラスに加えて、Catクラスに特有の値を定義します。

        //　耳のプロパティ
        public string Ear { get; set; }

        //　Catクラスに特有の鳴き声

        public string CatSing()
        {
            return "にゃー！";
        }
    }
}
