Algoritmo "semnome"

Var
   SM : real
   PR : real
   NS : real

Inicio
      escreval ("Digite o salário mensal:")
      leia (SM)
      escreval ("Digite o percentual do reajuste salarial em porcentagem:")
      leia (PR)
      NS <- SM+(SM*(PR/100))
      escreval ("Salário com reajuste:")
      escreval (NS)


Fimalgoritmo