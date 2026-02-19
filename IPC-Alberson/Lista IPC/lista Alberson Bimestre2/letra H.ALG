Algoritmo "semnome"
Var
   n1 : real    //Primeiro número
   n2 : real    //Segundo número
   n3 : real    // Terceiro número
   n4 : real    //Quarto número

   r1_n1 : real          //Divisão por 2  n1
   r2_n1 : real           //Divisão por 3 n1

   r1_n2 : real           //DIvisão por 2 n2
   r2_n2 : real           // Divissão por 3 n2

   r1_n3 : real           //Divisão por 2 n3
   r2_n3 : real           //Divisão por 3 n3

   r1_n4 : real           //DIvisão por 2 n4
   r2_n4 : real           //Divisão por 3 n4


Inicio
   escreval ("Digite um número")
   leia (n1)
   escreval ("Digite outro número")
   leia (n2)
   escreval ("Digite mais um número")
   leia (n3)
   escreval ("Digite outro número")
   leia (n4)

   r1_n1<- n1%2
   r2_n1<- n1%3

   r1_n2<- n2%2
   r2_n2<- n2%3

   r1_n3<- n3%2
   r2_n3<- n3%3

   r1_n4<- n4%2
   r2_n4<- n4%3


   se (r1_n1=0) entao
      escreval (n1," é divisível por 2")
   Fimse
    se (r2_n1=0) entao
        escreval (n1," é divisível por 3")
    Fimse
   se (r1_n2=0) entao
      escreval (n2," é divisível por 2")
   Fimse
   se (r2_n2=0) entao
        escreval (n2," é divisível por 3")
    Fimse
   se (r1_n3=0) entao
      escreval (n3," é divisível por 2")
   Fimse
   se (r2_n3=0) entao
        escreval (n3," é divisível por 3")
    Fimse
   se (r1_n4=0) entao
      escreval (n4," é divisível por 2")
   Fimse
   se (r2_n4=0) entao
        escreval (n4," é divisível por 3")
    Fimse


Fimalgoritmo