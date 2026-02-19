Algoritmo "semnome"
Var

   alunos : vetor [1..10] de caractere

   MEDIASBIMESTRAIS : vetor [1..10, 1..4] de real
   
   TOTALPONTOS : vetor [1..10] de real
   
   nota : real
   
   qtdAlum, contL, contC  : inteiro

   re_aprova_retido : caractere
   
procedimento LerAlunos ()

Var

   continuar : caractere

Inicio

   qtdAlum <- 0
   continuar <- "1"

   enquanto ((qtdAlum <= 10) e (continuar = "1")) faca

      qtdAlum <- qtdAlum + 1
      
      escreval ("Digite o nome de um aluno, máximo 10")
      leia (alunos[qtdAlum])

      repita

         escreval ("Digite 1 para continuar digitando ou 0 para parar")
         leia (continuar)
         
         se (continuar <> "0") e (continuar <> "1") entao
         
            escreval("Digite apenas 0 ou 1.")
            
         fimse

      ate ((continuar = "0") ou (continuar = "1"))

   fimenquanto

fimprocedimento

procedimento guardaNotas (recebeNota : real)

Var
Inicio

   MEDIASBIMESTRAIS[contL,contC] <- recebeNota

fimprocedimento

funcao somaPontos (nota1 : real; nota2 : real; nota3 : real; nota4 : real) : real
Var
Inicio

   retorne nota1 + nota2 + nota3 + nota4

fimfuncao


procedimento verificaSoma (soma1 : real; var estadoAlum : caractere)

Var
Inicio

      se ((soma1 < 24) e (soma1 >= 15)) entao
         estadoAlum <- "ALUNO REPROVADO"
      senao
           se (soma1 >= 24) entao
              estadoAlum <- "ALUNO APROVADO"
           senao
                se (soma1 < 15) entao
                   estadoAlum <- "ALUNO RETIDO"
                fimse
           fimse
      fimse

fimprocedimento

Inicio

   LerAlunos ()

   para contL de 1 ate qtdAlum passo 1 faca
      para ContC de 1 ate 4 passo 1 faca

         repita

            escreval ("Digite a ", contC,"ª nota do aluno ", alunos[contL])
            leia (nota)

            se ((nota < 0) ou (nota > 10)) entao
            
               escreval ("Notas só entre 0 e 10")
               
            fimse
            
         ate ((nota >= 0) e (nota <= 10))

         guardaNotas (nota)

      fimpara
   fimpara


   para contL de 1 ate qtdAlum passo 1 faca
        
             TOTALPONTOS[contL] <- somaPontos(MEDIASBIMESTRAIS[contL,1], MEDIASBIMESTRAIS[contL,2], MEDIASBIMESTRAIS[contL,3], MEDIASBIMESTRAIS[contL,4])
             
   fimpara
   
   para contL de 1 ate qtdAlum passo 1 faca

          verificaSoma(TOTALPONTOS[contL], re_aprova_retido)
          
          escreval (alunos[contL], ": ",  re_aprova_retido)

   fimpara

Fimalgoritmo