using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace krMO
{
    public partial class Form1 : Form
    {
        private readonly FabricCutterModel cutter = new FabricCutterModel();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboCutMethod.Items.AddRange(new string[] { "Способ 1", "Способ 2", "Способ 3" });
            comboCutMethod.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!TryReadInputs(out int f1, out int f2))
                return;

            int selectedMethod = comboCutMethod.SelectedIndex;

            var resultOld = cutter.Calculate(f1, f2, selectedMethod);
            var resultNew = cutter.Calculate(f2, f2, selectedMethod);

            double change = 100.0 * (resultNew.TotalItems - resultOld.TotalItems) / resultOld.TotalItems;

            textBox1.Text = $"Старое распределение: {resultOld.TotalItems} изделий\n" +
                            $"Доля ткани 2 по способу 1: {resultOld.Fabric2Method1Share:P1}";

            textBox2.Text = $"Новое распределение: {resultNew.TotalItems} изделий\n" +
                            $"Изменение: {change:+0.##;-0.##;0}%";
        }


        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "Text Files (*.txt)|*.txt";
            dialog.FileName = "Раскрой_результаты.txt";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                TxtExporter.SaveResult(dialog.FileName, textBox1.Text, textBox2.Text);
                MessageBox.Show("Результаты сохранены.");
            }
        }

        private bool TryReadInputs(out int fabric1, out int fabric2)
        {
            fabric1 = 0;
            fabric2 = 0;

            bool ok1 = int.TryParse(txtFabricWidth.Text, out fabric1);
            bool ok2 = int.TryParse(txtFabricHeight.Text, out fabric2);

            if (!ok1 || !ok2)
            {
                MessageBox.Show("Введите корректные целые значения для количества ткани.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (fabric1 <= 0 || fabric2 <= 0)
            {
                MessageBox.Show("Количество ткани должно быть положительным числом.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void txtFabricHeight_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            var myForm = new Form2();
            myForm.Show();
        }

        private void textBox2_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            var myForm = new Form3();
            myForm.Show();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }

    public class FabricCutterModel
    {
        public struct PlanResult
        {
            public int TotalItems;
            public double Fabric2Method1Share;
        }

        public PlanResult Calculate(int fabric1Units, int fabric2Units, int method)
        {
            switch (method)
            {
                case 0: return CalculateMethod1(fabric1Units, fabric2Units);
                case 1: return CalculateMethod2(fabric1Units, fabric2Units);
                case 2: return CalculateMethod3(fabric1Units, fabric2Units);
                default: return CalculateMethod1(fabric1Units, fabric2Units);
            }
        }

        private PlanResult CalculateMethod1(int fabric1Units, int fabric2Units)
        {
            int maxItems = 0;
            double bestY1Share = 0;

            for (int x1 = 0; x1 <= fabric1Units; x1++)
                for (int x2 = 0; x2 <= fabric1Units - x1; x2++)
                    for (int x3 = 0; x3 <= fabric1Units - x1 - x2; x3++)
                        for (int y1 = 0; y1 <= fabric2Units; y1++)
                            for (int y2 = 0; y2 <= fabric2Units - y1; y2++)
                                for (int y3 = 0; y3 <= fabric2Units - y1 - y2; y3++)
                                {
                                    int d1 = 2 * x1 + 4 * x3 + 12 * y1 + 1 * y3;
                                    int d2 = 3 * x2 + 3 * x3 + 4 * y2 + 6 * y3;
                                    int items = Math.Min(d1, d2);

                                    if (items > maxItems)
                                    {
                                        maxItems = items;
                                        bestY1Share = fabric2Units == 0 ? 0 : (double)y1 / fabric2Units;
                                    }
                                }

            return new PlanResult { TotalItems = maxItems, Fabric2Method1Share = bestY1Share };
        }
        private PlanResult CalculateMethod2(int fabric1Units, int fabric2Units)
        {
            int maxItems = 0;
            double bestY1Share = 0;

            for (int x1 = 0; x1 <= fabric1Units; x1++)
                for (int x2 = 0; x2 <= fabric1Units - x1; x2++)
                    for (int x3 = 0; x3 <= fabric1Units - x1 - x2; x3++)
                        for (int y1 = 0; y1 <= fabric2Units; y1++)
                            for (int y2 = 0; y2 <= fabric2Units - y1; y2++)
                                for (int y3 = 0; y3 <= fabric2Units - y1 - y2; y3++)
                                {
                                    int d1 = 2 * x1 + 4 * x3 + 6 * y1 + 1 * y3;
                                    int d2 = 1 * x2 + 6 * x3 + 4 * y2 + 6 * y3;
                                    int items = Math.Min(d1, d2);

                                    if (items > maxItems)
                                    {
                                        maxItems = items;
                                        bestY1Share = fabric2Units == 0 ? 0 : (double)y1 / fabric2Units;
                                    }
                                }

            return new PlanResult { TotalItems = maxItems, Fabric2Method1Share = bestY1Share };
        }

        private PlanResult CalculateMethod3(int fabric1Units, int fabric2Units)
        {
            int maxItems = 0;
            double bestY1Share = 0;

            for (int x1 = 0; x1 <= fabric1Units; x1++)
                for (int x2 = 0; x2 <= fabric1Units - x1; x2++)
                    for (int x3 = 0; x3 <= fabric1Units - x1 - x2; x3++)
                        for (int y1 = 0; y1 <= fabric2Units; y1++)
                            for (int y2 = 0; y2 <= fabric2Units - y1; y2++)
                                for (int y3 = 0; y3 <= fabric2Units - y1 - y2; y3++)
                                {
                                    int d1 = 4 * x1 + 4 * x3 + 12 * y1 + 4 * y3;
                                    int d2 = 4 * x2 + 3 * x3 + 4 * y2 + 4 * y3;
                                    int items = Math.Min(d1, d2);

                                    if (items > maxItems)
                                    {
                                        maxItems = items;
                                        bestY1Share = fabric2Units == 0 ? 0 : (double)y1 / fabric2Units;
                                    }
                                }

            return new PlanResult { TotalItems = maxItems, Fabric2Method1Share = bestY1Share };
        }


    }

    public static class TxtExporter
    {
        public static void SaveResult(string path, string oldResult, string newResult)
        {
            using (StreamWriter sw = new StreamWriter(path))
            {
                sw.WriteLine("ОПТИМАЛЬНЫЙ РАСКРОЙ");
                sw.WriteLine();
                sw.WriteLine("Сценарий 1 (Ткань1 = 2 × Ткань2):");
                sw.WriteLine(oldResult);
                sw.WriteLine();
                sw.WriteLine("Сценарий 2 (Ткань1 = Ткань2):");
                sw.WriteLine(newResult);
            }
        }
    }
}
