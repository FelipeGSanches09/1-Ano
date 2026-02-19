Algoritmo "semnome"
Var
   n1 : inteiro
   n2 : inteiro
   n3 : inteiro
   n4 : inteiro
   n5 : inteiro
Inicio
   escreval ("Digite um número")
   leia (n1)
   escreval ("Digite mais um número")
   leia (n2)
   escreval ("Digite outro número")
   leia (n3)
   escreval ("Digite mais um número")
   leia (n4)
   escreval ("Digite outro número")
   leia (n5)

   se ((n1>n2) e (n1>n3) e (n1>n4) e (n1>n5)) entao
      escreval (n1, " é o maior número")
   senao
      se ((n2>n1) e (n2>n3) e (n2>n4) e (n2>n5)) entao
         escreval (n2, " é o maior número")
      senao
         se ((n3>n2) e (n3>n1) e (n3>n4) e (n3>n5)) entao
            escreval (n3, " é o maior número")
         senao
            se ((n4>n2) e (n4>n3) e (n4>n1) e (n4>n5)) entao
               escreval (n4, " é o maior número")
            senao
               se ((n5>n2) e (n5>n3) e (n5>n4) e (n5>n1)) entao
                  escreval (n5, " é o maior número")
               Fimse
            Fimse
         Fimse
      Fimse
   Fimse
   se ((n1<n2) e (n1<n3) e (n1<n4) e (n1<n5)) entao
      escreval (n1, " é o menor número")
   senao
      se ((n2<n1) e (n2<n3) e (n2<n4) e (n2<n5)) entao
         escreval (n2, " é o menor número")
      senao
         se ((n3<n2) e (n3<n1) e (n3<n4) e (n3<n5)) entao
            escreval (n3, " é o menor número")
         senao
            se ((n4<n2) e (n4<n3) e (n4<n1) e (n4<n5)) entao
               escreval (n4, " é o menor número")
            senao
               se ((n5<n2) e (n5<n3) e (n5<n4) e (n5<n1)) entao
                  escreval (n5, " é o menor número")
               Fimse
            Fimse
         Fimse
      Fimse
   Fimse


Fimalgoritmo