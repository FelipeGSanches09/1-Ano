Algoritmo "semnome"
Var
   n1 : real
   n2 : real
   n3 : real

Inicio
   escreval ("Digite um número")
   leia (n1)
   escreval ("Digite outro número")
   leia (n2)
   escreval ("Digite mais um número")
   leia (n3)

   se ((n1<n2) e (n1<n3) e (n2<n3)) entao
      escreval (n1)
      escreval (n2)
      escreval (n3)
   senao
      se ((n1<n2) e (n1<n3) e (n2>n3)) entao
         escreval (n1)
         escreval (n3)
         escreval (n2)
      senao
         se ((n1<n2) e (n1>n3) e (n2>n3)) entao
            escreval (n3)
            escreval (n1)
            escreval (n2)
         senao
            se ((n1>n2) e (n1>n3) e (n2>n3)) entao
               escreval (n3)
               escreval (n2)
               escreval (n1)
            senao
               se ((n1>n2) e (n1<n3) e (n2<n3)) entao
                  escreval (n2)
                  escreval (n1)
                  escreval (n3)
               senao
                  escreval (n2)
                  escreval (n3)
                  escreval (n1)


               Fimse
            Fimse
         Fimse
      Fimse
   Fimse
Fimalgoritmo