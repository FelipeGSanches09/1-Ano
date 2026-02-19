#include <stdio.h> 
#include <stdlib.h>
#include <string.h>

#define max_alu 5

int numero_de_nomes = 0;


void nome(char nomes[max_alu][50]) {
	
    int cont = 0;
    char res[5]; 

    printf("Coloque no maximo 5 alunos ");
    
    do {
    	
    	
        if (cont > 0) {
        	
            printf("Digite outro nome ");
		}
        
        
        gets(nomes[cont]); 
        cont++;
		numero_de_nomes++;
		
	
		do{
        	if (cont < max_alu) {
         	   printf("Deseja continuar a digitar nome dos alunos? s ou n ");
          	  gets(res);
       	 	}
		}while ((res[0] != 'N' && res[0] != 'n') && (res[0] != 'S' && res[0] != 's'));
	
	
	
    } while (cont < max_alu && (res[0] == 's' || res[0] == 'S'));
    
}


void dados(float dados[max_alu][3], char nome[max_alu][50]) {
    int cont;
    for (cont = 0; cont < numero_de_nomes; cont++) {
    	
    	do{
        	printf("Digite o seu peso: %s\n ", nome[cont]);
        	scanf("%f", &dados[cont][0]);
    	} while (dados[cont][0] < 0);
    	
    	
    	do{
    	    printf("Digite sua altura: %s\n ", nome[cont]);
        	scanf("%f", &dados[cont][1]);	
        } while (dados[cont][1] < 0);
        
        
        do{
        	printf("Digite sua idade: %s\n ", nome[cont]);
        	scanf("%f", &dados[cont][2]);	
        } while (dados[cont][2] < 0);   
    }  
}

float calcular_imc(float peso, float altura) {
	
    return peso / (altura * altura);

}

void imc_todos(float dados[max_alu][3], float resul_imc_tds[max_alu]) {
	
    int cont;
    
    for (cont = 0; cont < numero_de_nomes; cont++) {
    	
        resul_imc_tds[cont] = calcular_imc(dados[cont][0], dados[cont][1]);
        
    }
    
}

float imc_22 (float imc[max_alu]){
	
	int cont, menor = 200, aux;
	
	for (cont = 0; cont < max_alu; cont++){
		
		if (imc[cont] > 22){
			
			
			if (imc[cont] - 22 < menor){
				menor = imc[cont] - 22;
				aux = cont;	
			}			
			
			
		} else {
			
			if (22 - imc[cont] < menor){
				
				menor = 22 - imc[cont];
				aux = cont;
			
				
			}	
			
		}
		
	}
	
	return aux;
				
}


// é chamdo no imc_todos pq a professora pediu e foi isso que eu entendi 

void resultados(char nomes[max_alu][50], float imcs[max_alu]) {
	
    int cont;
    
    for (cont = 0; cont < numero_de_nomes; cont++) {
    	
        printf("%s - IMC: %.2f\n", nomes[cont], imcs[cont]);
        
    }   
}



int main() {
	
    char nomes[max_alu][50];
    
    float dados_alunos[max_alu][3];
    
    float imcs[max_alu];

    nome(nomes);
    
    dados(dados_alunos, nomes);
    
    imc_todos(dados_alunos, imcs);
    
    resultados(nomes, imcs);
    
    int indice22 = imc_22(imcs);
    
    printf ("\nAluno: %s\nTem o IMC mais proximo de 22: %.2f",  nomes[indice22], imcs[indice22]);

    return 0;
}
