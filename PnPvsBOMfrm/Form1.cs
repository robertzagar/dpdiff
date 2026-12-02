using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace PnPvsBOMfrm
{
    public partial class Form1 : Form
    {
        //List<Komponenta> dpZbirka = new List<Komponenta>();
        Dictionary<String, String> dpZbirka = new Dictionary<string, string>();
        //List<Komponenta> xlsxZbirka = new List<Komponenta>();
        Dictionary<String, String> dpZbirka2 = new Dictionary<string, string>();

        String[] dp;

        public Form1(String[] args)
        {
            if (int.Parse(System.DateTime.Now.ToString("yyyy")) > 2028)
            {
                MessageBox.Show("License expired. Contact developer at robert.zagar@gmail.com to resolve the issue.");
                Environment.Exit(1);
            }
            InitializeComponent();
            groupBox4.AllowDrop = true;
            groupBox2.AllowDrop = true;
            button3.AllowDrop = true;

            if(args.Count() == 2)
            {
                    // reset
                    dpZbirka = new Dictionary<string, string>();
                    ReadDPFile(args[0], 1);
                    // reset
                    dpZbirka2 = new Dictionary<string, string>();
                    ReadDPFile(args[1], 2);
                    button3_Click(null,null);
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // reset
            dpZbirka = new Dictionary<string, string>();


            // Displays an OpenFileDialog so the user can select a Cursor.  
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Filter = "DP datoteke (*.dp)|*.dp";
            openFileDialog1.Title = "Izberi DP datoteko";

            // Show the Dialog.
            if (openFileDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                ReadDPFile(openFileDialog1.FileName, 1);
            }
        }
        private void button6_Click(object sender, EventArgs e)
        {
            // reset
            dpZbirka2 = new Dictionary<string, string>();


            // Displays an OpenFileDialog so the user can select a Cursor.  
            OpenFileDialog openFileDialog2 = new OpenFileDialog();
            openFileDialog2.Filter = "DP datoteke (*.dp)|*.dp";
            openFileDialog2.Title = "Izberi DP datoteko";

            // Show the Dialog.
            if (openFileDialog2.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                ReadDPFile(openFileDialog2.FileName,2);
            }
        }

        private void ReadDPFile(String filename, int zbirka)
        {
            richTextBox1.Clear();
            dp = File.ReadAllLines(filename);
            foreach (String s in dp)
            {
                if (s.StartsWith("#C "))
                {
                    Preveri(s, zbirka);
                }
            }
            if(zbirka == 1)
            {
                label3.Text = "Datoteka je naložena: najdenih " + dpZbirka.Count() + " komponent";
                label3.ForeColor = Color.Green;
                label4.Text = filename.Substring(filename.LastIndexOf('\\') + 1);
                label4.Text = label4.Text.Substring(0, label4.Text.LastIndexOf('.'));
            }
            else
            {
                label6.Text = "Datoteka je naložena: najdenih " + dpZbirka2.Count() + " komponent";
                label6.ForeColor = Color.Green;
                label2.Text = filename.Substring(filename.LastIndexOf('\\') + 1);
                label2.Text = label2.Text.Substring(0, label2.Text.LastIndexOf('.'));
            }
        }

        private void Preveri(String s, int zbirka)
        {
            string a, b;
            a = s.Substring(3, s.IndexOf(" ;") - 3);
            b = s.Substring(s.IndexOf(" ;") + 2);
            b = b.Substring(0, b.IndexOf(" ;"));
            if(zbirka == 1)
                dpZbirka.Add(b, a);
            else
                dpZbirka2.Add(b, a);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //reset
            richTextBox1.Clear();

            var diff = dpZbirka.Except(dpZbirka2).Concat(dpZbirka2.Except(dpZbirka));

            Dictionary<string, string> finalDiff = new Dictionary<string, string>();
            foreach (KeyValuePair<string, string> kvp in diff)
            {
                if(!finalDiff.ContainsKey(kvp.Key))
                {
                    finalDiff.Add(kvp.Key, kvp.Value);
                }
            }

            if (finalDiff.Count() == 0)
            {
                richTextBox1.AppendText("DP datoteki se popolnoma ujemata." + Environment.NewLine, Color.DarkGreen);
            }
            foreach (KeyValuePair<string, string> kvp in finalDiff)
            {
                    if (dpZbirka.ContainsKey(kvp.Key) && dpZbirka2.ContainsKey(kvp.Key))
                    {
                    richTextBox1.AppendText("Različna identa na poziciji: ", Color.Red);
                    richTextBox1.AppendText(kvp.Key, Color.Blue);
                    richTextBox1.AppendText(" .........", Color.Red);
                    richTextBox1.AppendText(label4.Text, Color.Green);
                    richTextBox1.AppendText(" ident: ", Color.Red);
                    richTextBox1.AppendText(dpZbirka[kvp.Key]);
                    richTextBox1.AppendText(" .........", Color.Red);
                    richTextBox1.AppendText(label2.Text, Color.Green);
                    richTextBox1.AppendText(" ident: ", Color.Red);
                    richTextBox1.AppendText(dpZbirka2[kvp.Key]);
                    richTextBox1.AppendText(Environment.NewLine, Color.Red);
                }
                    else if (dpZbirka.ContainsKey(kvp.Key) && !(dpZbirka2.ContainsKey(kvp.Key)))
                    {
                    richTextBox1.AppendText("Pozicija: ", Color.DarkRed);
                    richTextBox1.AppendText(kvp.Key, Color.Blue);
                    richTextBox1.AppendText(" je v ", Color.DarkRed);
                    richTextBox1.AppendText(label4.Text, Color.Green);
                    richTextBox1.AppendText(" in je ni v ", Color.DarkRed);
                    richTextBox1.AppendText(label2.Text, Color.Green);
                    richTextBox1.AppendText("." + Environment.NewLine, Color.DarkRed) ;
                    }
                    else if (!(dpZbirka.ContainsKey(kvp.Key)) && dpZbirka2.ContainsKey(kvp.Key))
                    {
                    richTextBox1.AppendText("Pozicija: ", Color.Crimson);
                    richTextBox1.AppendText(kvp.Key, Color.Blue);
                    richTextBox1.AppendText(" ni v ", Color.Crimson);
                    richTextBox1.AppendText(label4.Text, Color.Green);
                    richTextBox1.AppendText(" in je v ", Color.Crimson);
                    richTextBox1.AppendText(label2.Text, Color.Green);
                    richTextBox1.AppendText("." + Environment.NewLine, Color.Crimson);
                }
            }


        }

        private void groupBox2_DragDrop(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.Copy;
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files.Count() == 1)
            {
                // reset
                dpZbirka = new Dictionary<string, string>();
                ReadDPFile(files[0], 1);
            }
        }

        private void groupBox4_DragDrop(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.Copy;
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files.Count() == 1)
            {
                // reset
                dpZbirka2 = new Dictionary<string, string>();
                ReadDPFile(files[0], 2);
            }
        }

        private void groupBox2_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.All;
            else
            {
                String[] strGetFormats = e.Data.GetFormats();
                e.Effect = DragDropEffects.None;
            }
        }

        private void groupBox4_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.All;
            else
            {
                String[] strGetFormats = e.Data.GetFormats();
                e.Effect = DragDropEffects.None;
            }
        }

        private void button3_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.All;
            else
            {
                String[] strGetFormats = e.Data.GetFormats();
                e.Effect = DragDropEffects.None;
            }
        }

        private void button3_DragDrop(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.Copy;
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files.Count() == 2)
            {
                // reset
                dpZbirka = new Dictionary<string, string>();
                ReadDPFile(files[0], 1);
                // reset
                dpZbirka2 = new Dictionary<string, string>();
                ReadDPFile(files[1], 2);
                button3_Click(sender, e);
            }
        }
    }

    public static class RichTextBoxExtensions
    {
        public static void AppendText(this RichTextBox box, string text, Color color)
        {
            box.SelectionStart = box.TextLength;
            box.SelectionLength = 0;

            box.SelectionColor = color;
            box.AppendText(text);
            box.SelectionColor = box.ForeColor;
        }
    }
}
