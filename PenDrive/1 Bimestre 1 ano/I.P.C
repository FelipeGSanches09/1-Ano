Algoritmo "semnome"
var
 comodo : caractere
 largura : real
 comprimento : real
 compra  : real
 area : real
 Lamp : real
 voltagem : real
 total: real
 obra: real
 Inicio
 escreval("Digite comodo")
 leia(comodo)

 escreval ("Digite o valor do comprimento do comodo em M")
  leia(Comprimento)

  escreval ("Digite o valor da largura do comodo em M")
  leia(largura)

  escreval("Digite o valor da compra da compra da lampada")
  leia(compra)
  
 area <- comprimento * largura


 se (comodo = "Quarto")  entao
 escreval ("Area:",area)
 escreval ("potencia 15W/m2")
  voltagem<- 15*area
  Lamp <- voltagem/60
  escreval("Numero de lampadas necessarias:",Lamp)
   total <- Lamp*compra
   escreval("Valor da compra total de lampadas:",total)
    obra <- Lamp*5
    escreval ("Custo total da mao de obra", obra)
 senao
   se (comodo = "SALA DE TV")  entao
 escreval ("Area:",area)
 escreval ("potencia 15W/m2")
  voltagem<- 15*area
  Lamp <- voltagem/60
  escreval("Numero de lampadas necessarias:",Lamp)
   total <- Lamp*compra
   escreval("Valor da compra total de lampadas:",total)
    obra <- Lamp*5
    escreval ("Custo total da mao de obra", obra)

  senao
   se (comodo = "SALAS")  entao
 escreval ("Area:",area)
 escreval ("potencia 18W/m2")
  voltagem<- 18*area
  Lamp <- voltagem/60
  escreval("Numero de lampadas necessarias:",Lamp)
   total <- Lamp*compra
   escreval("Valor da compra total de lampadas:",total)
    obra <- Lamp*5
    escreval ("Custo total da mao de obra", obra)
    senao
    se  (comodo = "Cozinha")  entao
 escreval ("Area:",area)
 escreval ("potencia 18W/m2")
  voltagem<- 18*area
  Lamp <- voltagem/60
  escreval("Numero de lampadas necessarias:",Lamp)
   total <- Lamp*compra
   escreval("Valor da compra total de lampadas:",total)
    obra <- Lamp*5
    escreval ("Custo total da mao de obra", obra)
     senao
     se  (comodo = "VARANDAS")  entao
 escreval ("Area:",area)
 escreval ("potencia 18W/m2")
  voltagem<- 18*area
  Lamp <- voltagem/60
  escreval("Numero de lampadas necessarias:",Lamp)
   total <- Lamp*compra
   escreval("Valor da compra total de lampadas:",total)
    obra <- Lamp*5
    escreval ("Custo total da mao de obra", obra)
    senao
     se  (comodo = "ESCRITORIO")  entao
 escreval ("Area:",area)
 escreval ("potencia 20W/m2")
  voltagem<- 20*area
  Lamp <- voltagem/60
  escreval("Numero de lampadas necessarias:",Lamp)
   total <- Lamp*compra
   escreval("Valor da compra total de lampadas:",total)
    obra <- Lamp*5
    escreval ("Custo total da mao de obra", obra)
    







                  Fimse
               Fimse
           Fimse
        Fimse
     Fimse
 Fimse

Fimalgoritmo