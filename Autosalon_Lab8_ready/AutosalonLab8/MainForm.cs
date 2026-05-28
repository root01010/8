using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace AutosalonLab8;

public class MainForm : Form
{
    private readonly Label titleLabel = new();
    private readonly Label nameLabel = new();
    private readonly TextBox nameTextBox = new();
    private readonly Button helloButton = new();
    private readonly Label calcTitleLabel = new();
    private readonly TextBox firstNumberTextBox = new();
    private readonly TextBox secondNumberTextBox = new();
    private readonly ComboBox operationComboBox = new();
    private readonly Button calculateButton = new();
    private readonly Label resultLabel = new();
    private readonly ListBox historyListBox = new();
    private readonly Button clearButton = new();
    private readonly List<string> history = new();

    public MainForm()
    {
        Text = "Лабораторна робота №8 - Автосалон";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(760, 540);
        MinimumSize = new Size(700, 500);
        BackColor = Color.AntiqueWhite;
        Font = new Font("Segoe UI", 11F, FontStyle.Regular);

        BuildInterface();
    }

    private void BuildInterface()
    {
        titleLabel.Text = "Автосалон: форма привітання та калькулятор вартості";
        titleLabel.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        titleLabel.ForeColor = Color.DarkBlue;
        titleLabel.AutoSize = true;
        titleLabel.Location = new Point(24, 22);

        nameLabel.Text = "Введіть ім'я клієнта:";
        nameLabel.AutoSize = true;
        nameLabel.Location = new Point(28, 78);

        nameTextBox.Name = "nameTextBox";
        nameTextBox.Location = new Point(220, 74);
        nameTextBox.Size = new Size(250, 32);

        helloButton.Text = "Привіт";
        helloButton.Location = new Point(490, 72);
        helloButton.Size = new Size(130, 36);
        helloButton.BackColor = Color.LightSteelBlue;
        helloButton.Click += HelloButton_Click;

        calcTitleLabel.Text = "Розширений калькулятор з історією обчислень";
        calcTitleLabel.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        calcTitleLabel.AutoSize = true;
        calcTitleLabel.Location = new Point(28, 135);

        firstNumberTextBox.PlaceholderText = "Перше число";
        firstNumberTextBox.Location = new Point(32, 185);
        firstNumberTextBox.Size = new Size(150, 32);

        operationComboBox.Items.AddRange(new object[] { "+", "-", "*", "/" });
        operationComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        operationComboBox.SelectedIndex = 0;
        operationComboBox.Location = new Point(200, 185);
        operationComboBox.Size = new Size(70, 32);

        secondNumberTextBox.PlaceholderText = "Друге число";
        secondNumberTextBox.Location = new Point(290, 185);
        secondNumberTextBox.Size = new Size(150, 32);

        calculateButton.Text = "Обчислити";
        calculateButton.Location = new Point(460, 182);
        calculateButton.Size = new Size(130, 38);
        calculateButton.BackColor = Color.LightGreen;
        calculateButton.Click += CalculateButton_Click;

        resultLabel.Text = "Результат: -";
        resultLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        resultLabel.AutoSize = true;
        resultLabel.Location = new Point(32, 245);

        var historyTitle = new Label
        {
            Text = "Історія останніх 5 обчислень:",
            AutoSize = true,
            Location = new Point(32, 295)
        };

        historyListBox.Location = new Point(32, 325);
        historyListBox.Size = new Size(560, 120);

        clearButton.Text = "Очистити";
        clearButton.Location = new Point(610, 325);
        clearButton.Size = new Size(110, 36);
        clearButton.Click += (_, _) =>
        {
            history.Clear();
            historyListBox.Items.Clear();
            resultLabel.Text = "Результат: -";
            BackColor = Color.AntiqueWhite;
        };

        Controls.AddRange(new Control[]
        {
            titleLabel, nameLabel, nameTextBox, helloButton,
            calcTitleLabel, firstNumberTextBox, operationComboBox,
            secondNumberTextBox, calculateButton, resultLabel,
            historyTitle, historyListBox, clearButton
        });
    }

    private void HelloButton_Click(object? sender, EventArgs e)
    {
        string name = string.IsNullOrWhiteSpace(nameTextBox.Text) ? "клієнте" : nameTextBox.Text.Trim();
        MessageBox.Show($"Привіт, {name}! Ласкаво просимо до автосалону.", "Повідомлення");
        BackColor = Color.Honeydew;
        titleLabel.ForeColor = Color.DarkGreen;
    }

    private void CalculateButton_Click(object? sender, EventArgs e)
    {
        if (!double.TryParse(firstNumberTextBox.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double a) ||
            !double.TryParse(secondNumberTextBox.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double b))
        {
            MessageBox.Show("Введіть коректні числа.", "Помилка введення");
            return;
        }

        string operation = operationComboBox.SelectedItem?.ToString() ?? "+";
        double result;

        switch (operation)
        {
            case "+":
                result = a + b;
                break;
            case "-":
                result = a - b;
                break;
            case "*":
                result = a * b;
                break;
            case "/":
                if (Math.Abs(b) < 0.000001)
                {
                    MessageBox.Show("Ділення на нуль неможливе.", "Помилка");
                    return;
                }
                result = a / b;
                break;
            default:
                result = 0;
                break;
        }

        string line = $"{a:0.##} {operation} {b:0.##} = {result:0.##}";
        resultLabel.Text = "Результат: " + result.ToString("0.##");
        AddHistory(line);
        BackColor = Color.AliceBlue;
    }

    private void AddHistory(string value)
    {
        history.Insert(0, value);
        while (history.Count > 5)
        {
            history.RemoveAt(history.Count - 1);
        }

        historyListBox.Items.Clear();
        foreach (string item in history)
        {
            historyListBox.Items.Add(item);
        }
    }
}
