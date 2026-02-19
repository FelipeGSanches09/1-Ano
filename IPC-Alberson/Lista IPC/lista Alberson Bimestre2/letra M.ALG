Algoritmo "semnome"
Var
   Genero : caractere
   Nome : caractere
Inicio
   escreval ("Digite seu nome")
   leia (Nome)
   escreval ("Digite o seu gênero")
   leia (Genero)
   se (Genero="Masculino") entao
      escreval ("Ilmo. Sr.", Nome)
   Fimse
   se  (Genero="Feminino") entao
      escreval ("Ilma. Sra.", Nome)
   senao
        escreval ("Digite Masculino ou Feminino")
   Fimse
Fimalgoritmo