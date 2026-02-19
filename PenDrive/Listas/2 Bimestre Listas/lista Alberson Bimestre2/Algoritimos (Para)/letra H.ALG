Algoritmo "semnome"
Var
   Ex: inteiro
   B : real
   Cont : inteiro
   R : real

Inicio

   //Para
   R<-1
   escreval ("Estrutura Para")
   escreval ("Digite um número para ser a base")
   leia (B)
   escreval ("Digite um número para ser o expoente")
   leia (Ex)
   se ((B<0) ou (Ex<0)) entao
      escreval ("O expoente e a base tem que ser positivo")
   senao
      para Cont de 1 ate Ex passo 1 faca
         R<- R*B
      Fimpara
      escreva (B, " elevado a", Ex)
      escreval ("=", R)
   Fimse


   //Enquanto
   escreval ("Estrutura Enquanto")
   escreval ("Digite um número para ser a base")
   leia (B)
   escreval ("Digite um número para ser o expoente")
   leia (Ex)
   se ((B<0) ou (Ex<0)) entao
      escreval ("O expoente e a base tem que ser positivo")
   senao
   cont<-1
   R<-1
      enquanto (Cont<=Ex)faca
         R<- R*B
         cont<-cont+1
      Fimenquanto
      escreva (B, " elevado a", Ex)
      escreval ("=", R)
   Fimse



   //Repita
   escreval ("Estrutura Repita")
   escreval ("Digite um número para ser a base")
   leia (B)
   escreval ("Digite um número para ser o expoente")
   leia (Ex)
   se ((B<0) ou (Ex<0)) entao
      escreval ("O expoente e a base tem que ser positivo")
   senao
   cont<-1
   R<-1
      repita
         R<- R*B
         cont<-cont+1
      ate (cont>Ex)
      escreva (B, " elevado a", Ex)
      escreval ("=", R)
   Fimse

Fimalgoritmo
