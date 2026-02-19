Algoritmo "semnome"
Var
   Genero : caractere
   Nome : caractere

procedimento valor (x : caractere; y : caractere)
var
inicio
   enquanto ((y <> "Masculino") e (y <> "Feminino")) faca

      escreval ("Digite Masculino ou Feminino")
      leia (y)
   fimenquanto
   se (y="Masculino") entao
      escreval ("Ilmo. Sr.", x)
   senao

      escreval ("Ilma. Sra.", x)
   fimse
fimprocedimento

procedimento referencia (var x : caractere)
var
inicio
   enquanto ((x <> "Masculino") e (x <> "Feminino")) faca
      escreval ("Digite Masculino ou Feminino")
      leia (x)
   fimenquanto
fimprocedimento
Inicio
   escreval ("Digite seu nome")
   leia (Nome)
   escreval ("Digite o seu gênero")
   leia (Genero)

   valor (Nome,Genero)
   referencia (genero)

   se (Genero="Masculino") entao
      escreval ("Ilmo. Sr.", Nome)
   Fimse
   se  (Genero="Feminino") entao
      escreval ("Ilma. Sra.", Nome)
   fimse
Fimalgoritmo
