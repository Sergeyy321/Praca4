Opis projektu

Distributed Notes System to aplikacja rozproszona umożliwiająca użytkownikom rejestrację, logowanie oraz zarządzanie własnymi notatkami. Dane są synchronizowane w czasie rzeczywistym pomiędzy różnymi instancjami systemu (np. lokalny serwer oraz chmura), co pozwala na jednoczesną pracę wielu użytkowników.

Projekt został zrealizowany w technologii .NET z wykorzystaniem architektury klient–serwer oraz nowoczesnych narzędzi do komunikacji w czasie rzeczywistym.

🎯 Cele aplikacji

zarządzanie użytkownikami (rejestracja, logowanie, autoryzacja JWT)

tworzenie, edytowanie i usuwanie notatek (CRUD)

synchronizacja danych w czasie rzeczywistym

demonstracja pracy z systemem rozproszonym

praktyczne wykorzystanie Git w pracy zespołowej
Funkcjonalności aplikacji
Użytkownik:

rejestracja konta

logowanie do systemu

dostęp tylko do własnych notatek

Notatki:

dodawanie nowych notatek

edycja istniejących notatek

Uruchomienie projektu

Sklonuj repozytorium:

git clone https://github.com/username/distributed-notes-system.git


Skonfiguruj bazę danych w appsettings.json

Uruchom API:

dotnet run --project DistributedSystem.API

Uruchom UI:

dotnet run --project DistributedSystem.UI

usuwanie notatek

automatyczna synchronizacja zmian w czasie rzeczywistym
