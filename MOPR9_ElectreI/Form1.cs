namespace MOPR9_ElectreI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            dgV_Alternativa.RowCount = 4;
            dgV_Alternativa.ColumnCount = 3;
            dgV_Soglasie.RowCount = 4;
            dgV_Soglasie.ColumnCount = 4;
            dgV_Nesoglasie.RowCount = 4;
            dgV_Nesoglasie.ColumnCount = 4;

            dgV_Alternativa.Rows[0].Cells[0].Value = 280;
            dgV_Alternativa.Rows[0].Cells[1].Value = 50;
            dgV_Alternativa.Rows[0].Cells[2].Value = 10;

            dgV_Alternativa.Rows[1].Cells[0].Value = 200;
            dgV_Alternativa.Rows[1].Cells[1].Value = 50;
            dgV_Alternativa.Rows[1].Cells[2].Value = 60;

            dgV_Alternativa.Rows[2].Cells[0].Value = 180;
            dgV_Alternativa.Rows[2].Cells[1].Value = 80;
            dgV_Alternativa.Rows[2].Cells[2].Value = 20;

            dgV_Alternativa.Rows[3].Cells[0].Value = 150;
            dgV_Alternativa.Rows[3].Cells[1].Value = 120;
            dgV_Alternativa.Rows[3].Cells[2].Value = 50;

            nud_w1.Text = "3";
            nud_w2.Text = "2";
            nud_w3.Text = "1";
        }

        int[,] matrix = new int[4, 3]; //Матрица альтернатив 
        int[] w = new int[3]; //Матрица весов 
        double[] L = new double[3]; //Матрица длин шкал 
        double[,] C_matrix = new double[4, 4]; //Матрица согласия 
        double[,] D_matrix = new double[4, 4]; //Матрица несогласия

        public void Row_Compare_MC(int[,] mtr)
        {
            double sum_w = w[0] + w[1] + w[2]; // Сумма весов 

            for (int i = 0; i < 4; i++)
            {
                for (int i1 = 0; i1 < 4; i1++)
                {
                    // Главная диагональ: сравнение альтернативы самой с собой
                    if (i == i1)
                    {
                        C_matrix[i, i1] = 0.0;
                        continue;
                    }

                    int sum_row = 0;
                    for (int j = 0; j < 3; j++)
                    {
                        // Так как критерии на минимизацию, i лучше или равна i1, если её значение МЕНЬШЕ или РАВНО
                        if (mtr[i, j] <= mtr[i1, j])
                        {
                            sum_row += w[j];
                        }
                    }
                    C_matrix[i, i1] = sum_row / sum_w;
                }
            }
        }

        public void Row_Compare_MD(int[,] mtr)
        {
            double[] d = new double[3]; // Индексы несогласия по критериям

            for (int i = 0; i < 4; i++)
            {
                for (int i1 = 0; i1 < 4; i1++)
                {
                    if (i == i1)
                    {
                        D_matrix[i, i1] = 0.0;
                        continue;
                    }

                    Array.Clear(d, 0, d.Length); // Корректная очистка всех 3-х элементов

                    for (int j = 0; j < 3; j++)
                    {
                        // Проверяем, если i хуже чем i1 (значение больше, так как минимизация)
                        if (mtr[i, j] > mtr[i1, j])
                        {
                            d[j] = (double)(mtr[i, j] - mtr[i1, j]) / L[j];
                        }
                    }
                    D_matrix[i, i1] = d.Max();
                }
            }
        }

        //Создание матриц согласия и несогласия 
        private void btn_Create_Mtrxs_Click(object sender, EventArgs e)
        {
            if (nud_l1.Value == 0 || nud_l2.Value == 0 || nud_l3.Value == 0 ||
            nud_w1.Value == 0 || nud_w2.Value == 0 || nud_w3.Value == 0)
            {
                MessageBox.Show("Заполните все длины шкал и веса критериев!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Заполнение матрицы из таблицы 
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    matrix[i, j] = Convert.ToInt32(dgV_Alternativa.Rows[i].Cells[j].Value);
                }
            }

            // Заполнение матрицы весов критериев 
            w[0] = 3;
            w[1] = 2;
            w[2] = 1;

            // Заполнение матрицы длин шкал 
            L[0] = Convert.ToDouble(nud_l1.Value);
            L[1] = Convert.ToDouble(nud_l2.Value);
            L[2] = Convert.ToDouble(nud_l3.Value);

            // Вычисления
            Row_Compare_MC(matrix);
            Row_Compare_MD(matrix);

            // Вывод результатов в интерфейс
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    if (i == j)
                    {
                        dgV_Soglasie.Rows[i].Cells[j].Value = "-";
                        dgV_Nesoglasie.Rows[i].Cells[j].Value = "-";
                    }
                    else
                    {
                        dgV_Soglasie.Rows[i].Cells[j].Value = Math.Round(C_matrix[i, j], 2).ToString();
                        dgV_Nesoglasie.Rows[i].Cells[j].Value = Math.Round(D_matrix[i, j], 2).ToString();
                    }
                }
            }
        }

        //Расчет лучшей альтернативы 
        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tb_sogl.Text) || string.IsNullOrWhiteSpace(tb_nesogl.Text))
            {
                MessageBox.Show("Заполните все уровни!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Задание порогов: альфа (согласие) и бета (несогласие)
            double alpha = Convert.ToDouble(tb_sogl.Text);
            double beta = Convert.ToDouble(tb_nesogl.Text);

            // Матрица доминирования: true, если альтернатива i доминирует над j
            bool[,] dom_matrix = new bool[4, 4];

            // Сброс цвета ячеек перед расчетом
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    dgV_Soglasie[j, i].Style.BackColor = Color.White;
                    dgV_Nesoglasie[j, i].Style.BackColor = Color.White;
                }
            }

            // 1. Построение отношения доминирования
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    if (i == j) continue; // Пропускаем диагональ

                    // Проверка согласия (>= alpha) и несогласия (<= beta)
                    if (C_matrix[i, j] >= alpha && D_matrix[i, j] <= beta)
                    {
                        dom_matrix[i, j] = true;

                        // Подсвечиваем ячейки, которые выполнили условия доминирования
                        dgV_Soglasie[j, i].Style.BackColor = Color.LightGreen;
                        dgV_Nesoglasie[j, i].Style.BackColor = Color.LightGreen;
                    }
                }
            }

            // 2. Поиск недоминируемых альтернатив (Ядро)
            // Альтернатива i входит в ядро, если никто НЕ доминирует над ней (нет true в столбце i)
            List<string> bestAlternatives = new List<string>();
            string[] names = { "A", "B", "C", "D" };

            for (int j = 0; j < 4; j++) // Проверяем каждую альтернативу j
            {
                bool isDominated = false;
                for (int i = 0; i < 4; i++) // Проверяем, доминирует ли кто-то над ней
                {
                    if (dom_matrix[i, j])
                    {
                        isDominated = true;
                        break;
                    }
                }

                // Если никто не доминирует над j, она идет в ядро
                if (!isDominated)
                {
                    bestAlternatives.Add(names[j]);
                }
            }

            // 3. Вывод результатов
            if (bestAlternatives.Count == 1)
            {
                label_result.Text = $"Наилучшая альтернатива - {bestAlternatives[0]}";
            }
            else if (bestAlternatives.Count > 1 && bestAlternatives.Count < 4)
            {
                label_result.Text = $"Выделено ядро альтернатив: {string.Join(", ", bestAlternatives)}.\nНеобходимо сузить пороги.";
            }
            else
            {
                label_result.Text = "Решений нет (все альтернативы доминируют друг друга\nили пороги слишком жесткие).";
            }
        }

        private void tb_sogl_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(Char.IsDigit(e.KeyChar)))
            {
                if (e.KeyChar != (char)Keys.Back && (e.KeyChar != ','))
                {
                    e.Handled = true;
                }
            }
        }

        private void tb_nesogl_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(Char.IsDigit(e.KeyChar)))
            {
                if (e.KeyChar != (char)Keys.Back && (e.KeyChar != ','))
                {
                    e.Handled = true;
                }
            }
        }
    }
}
