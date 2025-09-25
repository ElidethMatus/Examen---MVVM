using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Examen2_Programacion_T32511054.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private string producto1;

        [ObservableProperty]
        private string producto2;

        [ObservableProperty]
        private string producto3;

        [ObservableProperty]
        private double subtotal;

        [ObservableProperty]
        private double descuentoAplicado;

        [ObservableProperty]
        private double totalPagar;

        [RelayCommand]
        private void Calcular()
        {
            try
            {
                double p1 = string.IsNullOrWhiteSpace(Producto1) ? 0 : Convert.ToDouble(Producto1);
                double p2 = string.IsNullOrWhiteSpace(Producto2) ? 0 : Convert.ToDouble(Producto2);
                double p3 = string.IsNullOrWhiteSpace(Producto3) ? 0 : Convert.ToDouble(Producto3);

                Subtotal = p1 + p2 + p3;

                if (Subtotal >= 1000 && Subtotal <= 4999.99)
                    DescuentoAplicado = 0.10;
                else if (Subtotal >= 5000 && Subtotal <= 9999.99)
                    DescuentoAplicado = 0.20;
                else if (Subtotal >= 10000 && Subtotal <= 19999.99)
                    DescuentoAplicado = 0.30;
                else if (Subtotal >= 20000)
                    DescuentoAplicado = 0;
                else
                    DescuentoAplicado = 0;

                double montoDescuento = Subtotal * DescuentoAplicado;
                TotalPagar = Subtotal - montoDescuento;
            }//Fin del try
            catch (Exception)
            {
                Subtotal = 0;
                DescuentoAplicado = 0;
                TotalPagar = 0;
            }
        }

        [RelayCommand]
        private void Limpiar()
        {
            Producto1 = string.Empty;
            Producto2 = string.Empty;
            Producto3 = string.Empty;

            Subtotal = 0;
            DescuentoAplicado = 0;
            TotalPagar = 0;
        }
    }//Fin del public class
}
