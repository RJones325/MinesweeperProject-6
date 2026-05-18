// Name: Ray Jones
// Course: CST-250
// Instructor: Gary Ratterree
// Date: 05/17/2026
// Assignment: Milestone 6 - Minesweeper Project

using MinesweeperClassLibrary.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Windows.Forms.DataVisualization.Charting;

namespace MinesweeperGUI
{
    public partial class Form4 : Form
    {
        private void Form4_Load(object sender, EventArgs e)
        {

        }
        private List<GameStat> scores = new List<GameStat>();
        private string filePath = "scores.txt";

        public Form4(GameStat newScore)
        {
            InitializeComponent();

            saveToolStripMenuItem.Click += saveToolStripMenuItem_Click;
            byNameToolStripMenuItem.Click += byNameToolStripMenuItem_Click;
            byScoreToolStripMenuItem.Click += byScoreToolStripMenuItem_Click;


            if (File.Exists(filePath))
            {
                LoadScores();
            }

            scores.Add(newScore);
            RefreshGrid();
            UpdateStats();
            DrawGraph();
        }
        private void UpdateStats()
        {
            lblGamesPlayed.Text = "Games Played: " + scores.Count;

            if (scores.Count > 0)
            {
                lblAverageScore.Text = "Average Score: " +
                    scores.Average(s => s.Score).ToString("0");

                lblAverageTime.Text = "Average Time: " +
                   scores.Count;
            }
            else
            {
                lblAverageScore.Text = "Average Score: 0";
                lblAverageTime.Text = "Average Time: 0";
            }
        }

        private void DrawGraph()
        {
            Graphics g = pnlScoreGraph.CreateGraphics();
            g.Clear(Color.White);

            if (scores.Count == 0)
            {
                return;
            }

            int maxScore = scores.Max(s => s.Score);
            int barWidth = 40;
            int spacing = 20;
            int x = 10;

            foreach (GameStat score in scores)
            {
                int barHeight = (score.Score * (pnlScoreGraph.Height - 30)) / maxScore;

                g.FillRectangle(
                    Brushes.Blue,
                    x,
                    pnlScoreGraph.Height - barHeight - 20,
                    barWidth,
                    barHeight);

                g.DrawString(
                    score.Name,
                    this.Font,
                    Brushes.Black,
                    x,
                    pnlScoreGraph.Height - 18);

                x += barWidth + spacing;
            }
        }

        private void RefreshGrid()

        {
            dgvScores.DataSource = null;
            dgvScores.DataSource = scores;
        }

        private void LoadScores()
        {
            scores.Clear();

            if (!File.Exists(filePath))
            {
                return;
            }

            foreach (string line in File.ReadAllLines(filePath))
            {
                string[] parts = line.Split(',');

                scores.Add(new GameStat
                {
                    Id = int.Parse(parts[0]),
                    Name = parts[1],
                    Score = int.Parse(parts[2]),
                    GameTime = DateTime.Parse(parts[3])
                });
            }
        }
        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            List<string> lines = new List<string>();

            foreach (GameStat score in scores)
            {
                lines.Add($"{score.Id},{score.Name},{score.Score},{score.GameTime}");
            }

            File.WriteAllLines(filePath, lines);

        }

        private void loadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadScores();
            RefreshGrid();
            UpdateStats();
            DrawGraph();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void byNameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            scores = scores.OrderBy(s => s.Name).ToList();
            RefreshGrid();
            UpdateStats();
            DrawGraph();
        }

        private void byScoreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            scores = scores.OrderByDescending(s => s.Score).ToList();
            RefreshGrid();
            UpdateStats();
            DrawGraph();
        }

        private void byDateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            scores = scores.OrderByDescending(s => s.GameTime).ToList();
            RefreshGrid();
            UpdateStats();
            DrawGraph();
        }
        public Form4()
        {
            InitializeComponent();

            saveToolStripMenuItem.Click += saveToolStripMenuItem_Click;
            byNameToolStripMenuItem.Click += byNameToolStripMenuItem_Click;
            byScoreToolStripMenuItem.Click += byScoreToolStripMenuItem_Click;

        }

        private void pnlScoreGraph_Paint(object sender, PaintEventArgs e)
        {
            DrawGraph();

        }
    }
}
