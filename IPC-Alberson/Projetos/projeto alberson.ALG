Algoritmo "semnome"

Var
   n, quebra1, quebra2, s1, s2, cont, r1, r2, x1, x2, d1, d2, f1, f2 : real

Inicio
   escreval ("Digite cada número do CPF")
   x1<- 10
   x2<- 11
   cont <-1
   enquanto (cont<=11) faca
      leia (n)
      quebra1<- n
      quebra2<- int(n)
      enquanto ((n<0) ou (n>=10) ou (quebra1<>quebra2)) faca
         escreval ("CPF inválido")
         leia (n)
         quebra1<- n
         quebra2<- int(n)
      fimenquanto
      se(cont<=9) entao
         r1<- n*x1
         s1<- s1+r1
         x1<-x1-1
      fimse

      se (cont<=10) entao
         r2<- n*x2
         s2<- s2+r2
         x2<- x2-1
      fimse

      se (cont = 10) entao
         d1<- n
      senao
         se (cont = 11)entao
            d2<-n
         fimse
      fimse
      cont<-cont+1
   fimenquanto

   f1<- s1%11
   f2<- s2%11

   se (f1<2) entao
      f1<-0
   senao
      f1<-11-f1
   fimse

   se (f2<2) entao
      f2<-0
   senao
      f2<-11-f2
   fimse

   se ((f1=d1) e (f2=d2) e (cont=12)) entao
      escreval ("O CPF é verdadeiro")
   senao
      escreval ("O CPF não é verdadeiro")
   fimse
Fimalgoritmo