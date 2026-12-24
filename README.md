# Biblioteka

Projekat iz predmeta PRMUIS: simulacija rada biblioteke sa jednim serverom i više klijenata.

**Tim:** Magdalena Popović i Iva Vukanović

## Mogućnosti

- prijava člana (novi član se registruje pri prvoj prijavi)
- lista dostupnih knjiga i provjera knjige po naslovu
- iznajmljivanje sa rokom od 14 dana i vraćanje knjige
- pregled knjiga koje je član iznajmio
- provjera isteklih rokova pri pokretanju servera i opomena članu pri prijavi
- dodavanje knjiga sa konzole servera
- čuvanje podataka u tekstualnim fajlovima

## Šema sistema

```mermaid
flowchart LR
    K1[Klijent 1]
    K2[Klijent 2]
    S["Server<br/>Socket.Select"]
    F[("knjige.txt<br/>clanovi.txt<br/>iznajmljivanja.txt")]

    K1 <-->|"UDP 15000: lista, provjera"| S
    K1 <-->|"TCP 16000: prijava, iznajmljivanje, vraćanje, moje knjige"| S
    K2 <-->|"UDP 15000"| S
    K2 <-->|"TCP 16000"| S
    S <--> F
```

## Komunikacija

| Protokol | Port | Namjena | Format |
|---|---|---|---|
| UDP | 15000 | lista i provjera knjiga | tekst: `LISTA` ili `PROVJERA\|naslov` |
| TCP | 16000 | prijava, iznajmljivanje, vraćanje, moje knjige | 4 bajta dužine + serijalizovana `Poruka` |

Server koristi neblokirajuće utičnice i jednim pozivom `Socket.Select` prati sve klijente.

## Projekti

- **Zajednicko**: klase koje koriste i server i klijent (`Knjiga`, `Clan`, `Iznajmljivanje`, `Poruka`, `TipPoruke`, `Prenos`)
- **Server**: mrežna komunikacija, pravila biblioteke i čuvanje podataka
- **Klijent**: meni i slanje zahtjeva serveru

## Pokretanje

Potrebni su Windows, .NET Framework 4.8 i Visual Studio koji podržava `.slnx` (2022 verzija 17.14 ili noviji).

1. Otvoriti `Biblioteka/Biblioteka.slnx` i uraditi **Build Solution**.
2. Pokrenuti `Server.exe`, pa jedan ili više `Klijent.exe` (nalaze se u folderima `bin/Debug`).
3. U klijentu unijeti IP adresu servera, ili samo Enter ako je server na istom računaru.

Komande na serveru:

```
dodaj naslov;autor;broj
lista
kraj
```
