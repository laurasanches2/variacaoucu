using System.Diagnostics;
using System.Windows;

namespace Avaliacao;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void BtnCalcular_OnClick(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtDistancia.Text) || string.IsNullOrWhiteSpace(txtPeso.Text))
        {
            MessageBox.Show("Campos de distancia e peso obrigatorios");
            return;
        }

        if (!decimal.TryParse(txtPeso.Text, out decimal pesoCarga) ||
            !decimal.TryParse(txtDistancia.Text, out decimal distanciaEntrega))
        {
            MessageBox.Show("Valores de distancia ou peso invalidos");
            return;
        }

        decimal tarifaBase = distanciaEntrega * 1.50m + pesoCarga * 0.50m;
        switch (cmbVeiculo.SelectedIndex)
        {
            case 1:

                tarifaBase = pesoCarga * 1.50m;
                break;
            case 2:
                tarifaBase = distanciaEntrega * 0.50m;
                break;
        }

        if (chkCupom.IsChecked == true)
        {
            tarifaBase *= 0.90m;
            
        }

        lblValorTotal.Text = $"R$ tarifa Base: {tarifaBase}";

        {
            
        }
    
    
    