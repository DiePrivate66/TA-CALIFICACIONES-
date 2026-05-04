namespace MauiApp2
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            // set default date to today
            var fechaPicker = this.FindByName<DatePicker>("FechaPicker");
            if (fechaPicker != null)
                fechaPicker.Date = DateTime.Now;

            // populate student list
            var studentPicker = this.FindByName<Picker>("StudentPicker");
            if (studentPicker != null)
            {
                studentPicker.Items.Add("Juan Pérez");
                studentPicker.Items.Add("María Gómez");
                studentPicker.Items.Add("Pedro Ruiz");
                studentPicker.Items.Add("Ana Martínez");
                studentPicker.Items.Add("Carlos López");
                if (studentPicker.Items.Count > 0)
                    studentPicker.SelectedIndex = 0;
            }
        }

        private async void OnCalculateClicked(object? sender, EventArgs e)
        {
            var studentPicker = this.FindByName<Picker>("StudentPicker");
            string student = studentPicker?.SelectedItem as string ?? "-";

            var s1Entry = this.FindByName<Entry>("Seguimiento1Entry");
            var e1Entry = this.FindByName<Entry>("Examen1Entry");
            var s2Entry = this.FindByName<Entry>("Seguimiento2Entry");
            var e2Entry = this.FindByName<Entry>("Examen2Entry");

            bool ok1 = double.TryParse(s1Entry?.Text, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out double s1);
            bool ok2 = double.TryParse(e1Entry?.Text, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out double e1);
            bool ok3 = double.TryParse(s2Entry?.Text, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out double s2);
            bool ok4 = double.TryParse(e2Entry?.Text, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out double e2);

            if (!ok1 || !ok2 || !ok3 || !ok4)
            {
                await DisplayAlert("Error", "Todas las notas deben ser números válidos (usar punto como decimal).", "Aceptar");
                return;
            }

            // validate ranges 0-10
            if (!InRange(s1) || !InRange(e1) || !InRange(s2) || !InRange(e2))
            {
                await DisplayAlert("Error", "Todas las notas deben estar en el rango 0 a 10.", "Aceptar");
                return;
            }

            // weights: seguimiento 0.3, examen 0.2
            double parcial1 = s1 * 0.3 + e1 * 0.2;
            double parcial2 = s2 * 0.3 + e2 * 0.2;
            double final = parcial1 + parcial2;

            string estado;
            if (final >= 7.0)
                estado = "APROBADO";
            else if (final >= 5.0)
                estado = "COMPLEMENTARIO";
            else
                estado = "REPROBADO";

            var estadoLabel = this.FindByName<Label>("EstadoLabel");
            var parcial1Label = this.FindByName<Label>("Parcial1Label");
            var parcial2Label = this.FindByName<Label>("Parcial2Label");
            var finalLabel = this.FindByName<Label>("FinalLabel");

            if (estadoLabel != null) estadoLabel.Text = $"Estado: {estado}";
            if (parcial1Label != null) parcial1Label.Text = $"Nota Parcial 1: {parcial1:0.00}";
            if (parcial2Label != null) parcial2Label.Text = $"Nota Parcial 2: {parcial2:0.00}";
            if (finalLabel != null) finalLabel.Text = $"Nota Final: {final:0.00}";

            var fechaPicker = this.FindByName<DatePicker>("FechaPicker");
            string fechaFormateada;
            if (fechaPicker == null)
            {
                fechaFormateada = DateTime.Now.ToString("dd/MM/yyyy");
            }
            else
            {
                var raw = fechaPicker.GetValue(DatePicker.DateProperty);
                if (raw is System.DateTime dt)
                    fechaFormateada = dt.ToString("dd/MM/yyyy");
                else if (raw is System.DateOnly d)
                    fechaFormateada = d.ToDateTime(System.TimeOnly.MinValue).ToString("dd/MM/yyyy");
                else
                    fechaFormateada = fechaPicker.Date.ToString();
            }

            string mensaje = "Nombre: " + student + "\n" +
                             "Fecha: " + fechaFormateada + "\n" +
                             "Nota Parcial 1: " + parcial1.ToString("0.00") + "\n" +
                             "Nota Parcial 2: " + parcial2.ToString("0.00") + "\n" +
                             "Nota Final: " + final.ToString("0.00") + "\n" +
                             "Estado: " + estado;

            await DisplayAlert("Resultado", mensaje, "Aceptar");
        }

        private bool InRange(double v)
        {
            return v >= 0.0 && v <= 10.0;
        }
    }
}
