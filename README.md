# TalSökaren

Ett C#-konsolprogram som söker igenom en text efter tal där första och sista siffran är samma.

Programmet:
- Läser in en text från användaren
- Hittar tal där:
  - första och sista siffran är samma
  - samma siffra inte finns inne i talet
- Markerar hittade tal i cyan färg
- Räknar ut summan av alla hittade tal

## Exempel

### Input
abc1231hej404test898

### Output
abc1231hej404test898
      ^^^^
Totala summan är: 2133

## Regler för giltiga tal

Ett tal måste:
- Börja och sluta med samma siffra
- Inte innehålla samma siffra i mitten

### Giltiga exempel
- 121
- 404
- 898

### Ogiltiga exempel
- 1221 (innehåller samma siffra i mitten)
- 111 (samma siffra överallt)

## Teknik
- Språk: C#
- Typ: Console Application
- Använder:
  - loops
  - if-satser
  - List<long>
  - string.Substring()
  - char.IsDigit()

## Starta programmet

1. Öppna projektet i Visual Studio
2. Kör programmet
3. Skriv in en text med både bokstäver och siffror

## Författare
Vendela
