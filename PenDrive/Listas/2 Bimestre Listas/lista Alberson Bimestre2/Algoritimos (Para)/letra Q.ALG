Algoritmo "semnome"
Var
   Cont : inteiro
   A : real
   L : real
   C : real
   Aux : real
   Opcao : caractere
   Como : caractere
Inicio

   //Para
   escreval ("Estrutura Para")
   Aux<-0
   escreval ("Você quer começar? Sim ou Não")
   leia (Opcao)
   para Cont de 1 ate 1 passo 1 faca
      se (Opcao="Sim") entao
         escreval ("Digite o nome do cômodo")
         leia (Como)
         escreval ("Digite o comprimento do cômodo, em metros")
         leia (C)
         escreval ("Digite a largura do cômodo, em metros")
         leia (L)
         A<-L*C
         Aux<-Aux+A
         escreva ("A área do(a)", Como)
         escreva (" é", A)
         escreval ("m²")
         escreval ("Você quer continuar? Sim ou Não")
         leia (Opcao)
         Cont<-Cont-1
      Fimse
   Fimpara
   escreva ("A área residencial digitada é", Aux)
   escreval ("m²")
   //Enquanto
   escreval ("")
   escreval ("Estrutura Enquanto")
   Aux<-0
   escreval ("Você quer começar? Sim ou Não")
   leia (Opcao)
   enquanto (Opcao="Sim") faca
      escreval ("Digite o nome do cômodo")
      leia (Como)
      escreval ("Digite o comprimento do cômodo, em metros")
      leia (C)
      escreval ("Digite a largura do cômodo, em metros")
      leia (L)
      A<-L*C
      Aux<-Aux+A
      escreva ("A área do(a)", Como)
      escreva (" é", A)
      escreval ("m²")
      escreval ("Você quer continuar? Sim ou Não")
      leia (Opcao)
   Fimenquanto
   escreva ("A área residencial digitada é", Aux)
   escreval ("m²")

   //Repita
   escreval ("")
   escreval ("Estrutura Repita")
   Aux<-0
   repita
      escreval ("Digite o nome do cômodo")
      leia (Como)
      escreval ("Digite o comprimento do cômodo, em metros")
      leia (C)
      escreval ("Digite a largura do cômodo, em metros")
      leia (L)
      A<-L*C
      Aux<-Aux+A
      escreva ("A área do(a)", Como)
      escreva (" é", A)
      escreval ("m²")
      escreval ("Você quer continuar? Sim ou Não")
      leia (Opcao)
   ate (Opcao="Não")
   escreva ("A área residencial digitada é", Aux)
   escreval ("m²")

Fimalgoritmo