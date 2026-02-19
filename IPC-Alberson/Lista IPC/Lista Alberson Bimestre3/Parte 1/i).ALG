Algoritmo "semnome"
Var
   A : vetor [1..5] de real
   B : vetor [1..5] de real
   C : vetor [1..5] de real
   D : vetor [1..15] de real
   Cont1, Cont2, Cont3 : inteiro
Inicio
   Cont2<-1
   Cont3<-1
   para Cont1 de 1 ate 15 passo 1 faca
      se (Cont1<=5) entao
         escreval ("Digigte um número")
         leia (A[Cont1])
      senao
         se ((Cont1>= 5) e (Cont1 <=10)) entao
            escreval ("Digigte outro número")
            leia (B[Cont2])
            Cont2<-Cont2+1
         senao
            se (Cont1>=10) entao
               escreval ("Digite mais um número")
               leia (C[Cont3])
               Cont3<-Cont3+1
            fimse
         fimse
      fimse
   fimpara
   Cont2<-1
   Cont3<-1
   para Cont1 de 1 ate 15 passo 1 faca
      se (Cont1<=5) entao
         D[Cont1]<-A[Cont1]
      senao
         se ((Cont1>=5) e (Cont1<=10)) entao
            D[Cont1]<- B[Cont2]
            Cont2<-Cont2+1
         senao
            D[Cont1]<- C[Cont3]
            Cont3<-Cont3+1
         fimse
      fimse
   fimpara
   para Cont1 de 1 ate 15 passo 1 faca
      escreval ("Conjunto D:", D[Cont1])
   fimpara




Fimalgoritmo