using System;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace MauiAppJogoDaVelha
{
    public partial class MainPage : ContentPage
    {
        string vez = "X";

        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            btn.IsEnabled = false;

            if (vez == "X")
            {
                btn.Text = "X";
                btn.TextColor = Colors.Red;   // X vermelho
                vez = "O";
            }
            else
            {
                btn.Text = "O";
                btn.TextColor = Colors.Blue;  // O azul
                vez = "X";
            }

            VerificarGanhador();
        }

        void VerificarGanhador()
        {
            string[,] b =
            {
                { btn10.Text, btn11.Text, btn12.Text },
                { btn20.Text, btn21.Text, btn22.Text },
                { btn30.Text, btn31.Text, btn32.Text }
            };

            string[][] combinacoes = new string[][]
            {
                new []{ b[0,0], b[0,1], b[0,2] },
                new []{ b[1,0], b[1,1], b[1,2] },
                new []{ b[2,0], b[2,1], b[2,2] },
                new []{ b[0,0], b[1,0], b[2,0] },
                new []{ b[0,1], b[1,1], b[2,1] },
                new []{ b[0,2], b[1,2], b[2,2] },
                new []{ b[0,0], b[1,1], b[2,2] },
                new []{ b[0,2], b[1,1], b[2,0] }
            };

            foreach (var c in combinacoes)
            {
                if (c[0] == "X" && c[1] == "X" && c[2] == "X")
                {
                    DisplayAlert("Parabéns!", "O X ganhou!", "OK");
                    Zerar();
                    return;
                }

                if (c[0] == "O" && c[1] == "O" && c[2] == "O")
                {
                    DisplayAlert("Parabéns!", "A bolinha (O) ganhou!", "OK");
                    Zerar();
                    return;
                }
            }
        }

        void Zerar()
        {
            Button[] botoes =
            {
                btn10, btn11, btn12,
                btn20, btn21, btn22,
                btn30, btn31, btn32
            };

            foreach (Button b in botoes)
            {
                b.Text = "";
                b.IsEnabled = true;
                b.TextColor = Colors.White;
            }

            vez = "X";
        }

        void Reiniciar_Clicked(object sender, EventArgs e)
        {
            Zerar();
        }
    }
}