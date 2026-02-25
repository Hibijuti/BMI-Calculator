using System;

namespace BMICalculatorApp;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCalculateClicked(object sender, EventArgs e)
    {
        if (double.TryParse(HeightEntry.Text, out double heightCm) &&
            double.TryParse(WeightEntry.Text, out double weightKg))
        {
            double heightM = heightCm / 100;
            double bmi = weightKg / (heightM * heightM);

            string category = GetBMICategory(bmi);

            ResultLabel.Text = $"Your BMI: {bmi:F2}\nCategory: {category}";
        }
        else
        {
            ResultLabel.Text = "Please enter valid numbers.";
        }
    }

    private string GetBMICategory(double bmi)
    {
        if (bmi < 18.5)
            return "Underweight";
        else if (bmi < 24.9)
            return "Normal weight";
        else if (bmi < 29.9)
            return "Overweight";
        else
            return "Obese";
    }
}