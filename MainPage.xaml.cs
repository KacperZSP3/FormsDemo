// ============================================================================
// LEKCJA: Tworzenie formularzy rejestracji/logowania
// Plik: FormularzPage.xaml.cs — logika formularza rejestracji
// ============================================================================
//
// SPIS ODNIESIEŃ DO LEKCJI:
//   - OnFieldTextChanged()        → Sekcja 2.4: Zdarzenia TextChanged
//   - OnKrajPickerChanged()       → Sekcja 4.2: SelectedIndexChanged
//   - OnRegulaminCheckedChanged() → Sekcja 6.1: CheckedChanged
//   - OnRejestrujClicked()        → Sekcja 7: Budowanie formularza
//
// ============================================================================

namespace FormsDemo
{
    public partial class MainPage : ContentPage
    {
       
        public MainPage()
        {
            InitializeComponent();
        }


        /// <summary>
        /// Walidacja "na żywo" — reaguje na każdą zmianę tekstu w Entry.
        /// >>>Sekcja 2.4: Zdarzenia TextChanged, Completed
        ///
        /// TextChanged jest wywoływane przy KAŻDEJ zmianie tekstu.
        /// TextChangedEventArgs zawiera:
        ///   - OldTextValue: tekst przed zmianą
        ///   - NewTextValue: tekst po zmianie
        ///
        /// Używamy sender do identyfikacji, które pole się zmieniło.
        /// </summary>
        private void OnFieldTextChanged(object sender, TextChangedEventArgs e)
        {
            var entry = (Entry)sender;

            // >>> Sekcja 2.4 — Identyfikacja pola przez x:Name
            if (entry == ImieEntry)
            {
                // Ukryj błąd, gdy pole nie jest puste
                ImieError.IsVisible = string.IsNullOrWhiteSpace(e.NewTextValue);
            }
            else if (entry == EmailEntry)
            {
                // Prosta walidacja email — sprawdzamy @ i .
                bool isValid = !string.IsNullOrWhiteSpace(e.NewTextValue)
                               && e.NewTextValue.Contains("@")
                               && e.NewTextValue.Contains(".");
                EmailError.IsVisible = !string.IsNullOrWhiteSpace(e.NewTextValue) && !isValid;
            }
            else if (entry == HasloEntry)
            {
                // Hasło musi mieć minimum 6 znaków
                // >>> Sekcja 2.1 — MaxLength ogranicza maks, tu sprawdzamy minimum
                HasloError.IsVisible = !string.IsNullOrWhiteSpace(e.NewTextValue)
                                       && e.NewTextValue.Length < 6;
            }
        }


        /// <summary>
        /// Reakcja na wybór kraju z Picker.
        /// >>>Sekcja 4.2: SelectedItem, SelectedIndex, SelectedIndexChanged
        ///
        /// SelectedIndex = -1 oznacza brak wyboru.
        /// SelectedItem zawiera wybrany obiekt (tu: string z nazwą kraju).
        /// </summary>
        private void OnKrajPickerChanged(object sender, EventArgs e)
        {
            var picker = (Picker)sender;

            // >>> Sekcja 4.2 — SelectedIndex jest indeksem (0-based)
            if (picker.SelectedIndex != -1)
            {
                // Można tu reagować na zmianę wyboru
                // np. wyświetlić kod telefoniczny kraju
            }
        }


        /// <summary>
        /// Reakcja na zaznaczenie/odznaczenie CheckBox regulaminu.
        /// >>>Sekcja 6.1: IsChecked, CheckedChanged
        ///
        /// CheckedChangedEventArgs.Value zawiera nowy stan (bool).
        /// </summary>
        private void OnRegulaminCheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            // >>> Sekcja 6.1 — e.Value = nowy stan CheckBox
            RegulaminError.IsVisible = !e.Value;
        }


        /// <summary>
        /// Obsługa przycisku "Zarejestruj się" — zbiera i waliduje dane.
        /// >>>Sekcja 7: Budowanie formularza
        ///
        /// Proces:
        /// 1. Zebranie danych ze wszystkich kontrolek
        /// 2. Walidacja każdego pola
        /// 3. Wyświetlenie błędów lub potwierdzenia
        ///
        /// Właściwość .Text (Entry/Editor) zwraca wpisany tekst.
        /// Właściwość .SelectedItem (Picker) zwraca wybrany element.
        /// Właściwość .Date (DatePicker) zwraca wybraną datę.
        /// Właściwość .IsChecked (CheckBox) zwraca stan zaznaczenia.
        /// </summary>
        private async void OnRejestrujClicked(object sender, EventArgs e)
        {
            // --- Zbieranie danych z kontrolek ---

            // >>> Sekcja 2.1 — Entry.Text zwraca wpisany tekst
            string imie = ImieEntry.Text?.Trim() ?? "";
            string email = EmailEntry.Text?.Trim() ?? "";
            string haslo = HasloEntry.Text ?? "";
            string telefon = TelefonEntry.Text?.Trim() ?? "";

            // >>> Sekcja 4.2 — Picker.SelectedItem zwraca wybrany element
            string kraj = KrajPicker.SelectedItem?.ToString() ?? "";

            // >>> Sekcja 5.1 — DatePicker.Date zwraca DateTime
            DateTime dataUrodzenia = DataUrodzeniaDatePicker.Date.Value;

            // >>> Sekcja 3 — Editor.Text zwraca tekst wielowierszowy
            string uwagi = UwagiEditor.Text?.Trim() ?? "";

            // >>> Sekcja 6.1 — CheckBox.IsChecked zwraca bool
            bool regulaminZaakceptowany = RegulaminCheckBox.IsChecked;


            // --- Walidacja ---
            var bledy = new List<string>();

            if (string.IsNullOrWhiteSpace(imie))
                bledy.Add("Podaj imię i nazwisko.");

            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@") || !email.Contains("."))
                bledy.Add("Podaj poprawny adres email.");

            if (haslo.Length < 6)
                bledy.Add("Hasło musi mieć minimum 6 znaków.");

            if (string.IsNullOrWhiteSpace(kraj))
                bledy.Add("Wybierz kraj.");

            if (!regulaminZaakceptowany)
                bledy.Add("Musisz zaakceptować regulamin.");


            // --- Wyświetlenie wyników ---
            if (bledy.Count > 0)
            {
                // Wyświetlenie błędów
                ImieError.IsVisible = string.IsNullOrWhiteSpace(imie);
                EmailError.IsVisible = string.IsNullOrWhiteSpace(email)
                                       || !email.Contains("@") || !email.Contains(".");
                HasloError.IsVisible = haslo.Length < 6;
                RegulaminError.IsVisible = !regulaminZaakceptowany;

                // >>>Sekcja 2 — DisplayAlert z informacją o błędach
                await DisplayAlert("Błąd rejestracji",
                    string.Join("\n", bledy), "OK");
            }
            else
            {
                // Sukces — wyświetlenie podsumowania
                WynikFrame.IsVisible = true;
                WynikLabel.Text = $"Rejestracja udana!\n\n" +
                                  $"Imię: {imie}\n" +
                                  $"Email: {email}\n" +
                                  $"Telefon: {(string.IsNullOrWhiteSpace(telefon) ? "brak" : telefon)}\n" +
                                  $"Kraj: {kraj}\n" +
                                  $"Data urodzenia: {dataUrodzenia:d}\n" +
                                  $"Uwagi: {(string.IsNullOrWhiteSpace(uwagi) ? "brak" : uwagi)}";

                await DisplayAlert("Sukces", "Rejestracja przebiegła pomyślnie!", "OK");
            }
        }
    }
}
