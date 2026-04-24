using System;
using System.Collections.Generic;

namespace JogodeVelocidade
{
    public partial class MainPage : ContentPage
    {
        List<Button> buttons = new List<Button>();
        int activeIndex = -1;
        int score = 0;
        Random random = new Random();

        public MainPage()
        {
            InitializeComponent();
            CreateGrid();
            SetNewActive();
        }

        void CreateGrid()
        {
            int index = 0;

            for (int row = 0; row < 4; row++)
            {
                for (int col = 0; col < 4; col++)
                {
                    var btn = new Button
                    {
                        BackgroundColor = Color.FromArgb("#2a2a2a"),
                        CornerRadius = 10
                    };

                    int currentIndex = index;

                    btn.Clicked += (s, e) => OnSquareClicked(currentIndex);

                    GameGrid.Add(btn, col, row);
                    buttons.Add(btn);

                    index++;
                }
            }
        }

        void OnSquareClicked(int index)
        {
            if (index == activeIndex)
            {
                score++;
            }
            else
            {
                score--;
            }

            ScoreLabel.Text = $"Pontuação: {score}";
            SetNewActive();
        }

        void SetNewActive()
        {
            // Resetar cores
            foreach (var btn in buttons)
            {
                btn.BackgroundColor = Color.FromArgb("#2a2a2a");
            }

            activeIndex = random.Next(0, buttons.Count);

            // Destacar ativo
            buttons[activeIndex].BackgroundColor = Color.FromArgb("#a020f0");
        }

        void OnResetClicked(object sender, EventArgs e)
        {
            score = 0;
            ScoreLabel.Text = "Pontuação: 0";
            SetNewActive();
        }
    }
}