#include <stdio.h>
#include <stdlib.h>


int main(int argc, char *argv[]) {

	int dec1, dec2, bi1, bi2, bi3, oc1=0, oc2, oc3, op, n, cont, aux, he1, he2, r; 

	bi3= 0;
	oc3 =0;
	dec1 =0;
	r=0;
	do{
		printf ("\nDigite uma das opcoes\n");
		printf ("1: Decimal para binario\n");	
			printf ("2: Decimal para hexa (maximo 255)\n");	
			printf ("3: Decimal para octal\n");	
			printf ("4: Octal para Decimal\n");	
				printf ("5: Binario de 8 digito para decimal\n");	
				printf ("6: Binario de 8 digitos para hexadecimal\n");	
			printf ("7: Sair\n");
			scanf ("%i", &op);
			aux = 1;
			if (op==1){
				printf ("Digite o numero para ser convertido\n");
				scanf ("%i", &n);
				bi1= n;
				bi2= n;
				r=0;

				do{
					bi1= n%2;
					r= r+aux*bi1;
					aux = aux*10;
					n =n/2;
				}while (n>=1);
				
				printf("Resultado da conversa : %i \n", r);

			}else if (op == 2){
				printf ("Digite o numero para ser convertido\n");
				scanf ("%i", &n);
				he1 = n;
				he2 = n;
				he1 = he2%16;
				he2 = he2/16;
				
				if (he2<10){
					printf ("Resultado da conversa : %i", he2);
				}
				if (he2>=10 || he2<= 15){
					if (he2==10){
						printf ("A");
					}	
					if (he2==11){
						printf ("B");
					}
					if (he2==12){
						printf ("C");
					}
					if (he2==13){
						printf ("D");
					}
					if (he2==14){
						printf ("E");
					}if (he2==15){
						printf ("F");
					}
				} 
				if (he1<10){
				printf ("%i", he1);
				} else if (he1>=10 || he1<= 15){
					if (he1==10){
						printf ("A");
					}	
					if (he1==11){
						printf ("B");
					}
					if (he1==12){
						printf ("C");
					}
					if (he1==13){
						printf ("D");
					}
					if (he1==14){
						printf ("E");
					}if (he1==15){
						printf ("F");
					}
				}
            } else if (op == 3) {

				printf("Digite o numero para ser convertido\n");
				scanf("%i", &n);
				oc2 = n;


				while (oc2 > 0) {
					oc1 = oc2 % 8;              
					r = r + oc1 * aux;     
					aux = aux * 10;   
					oc2 = oc2 / 8;       
				}
				printf("Resultado da conversa %d \n", r);
			} else
	
	if (op == 4){
		printf("Digite o numero para ser convertido\n");
	scanf("%i", &n);	
	aux = 1;
	dec1= 0;
		while (n>0){
			dec1 = n %10;
			r = r+ aux * dec1;
			aux = aux * 8; 
			n /= 10;

		}
		printf("Resultado da conversa : %i \n",r);
	} else
	
	if (op == 5){
		printf("Digite o numero para ser convertido de 8 digitos\n");
		scanf("%d", &n);
		dec1 = 0;
		aux = 1;
		cont = 0;
		dec2 = 0;
		bi1 = n;
		cont = 0;
		while (cont< 8){
			dec1 = bi1 % 10;
			dec2 = dec2 + dec1*aux;  
			aux = aux * 2;
			bi1 = bi1/10;
			cont= cont+1;	
		} 
		printf ("Resultado da conversa : %i \n", dec2);	
	}	else					
	if (op == 6){
		printf("Digite o numero para ser convertido de 8 digitos\n");
		scanf("%d", &n);
		dec1 = 0;
		aux = 1;
		cont = 0;
		dec2 = 0;
		bi1 = n;
		while (bi1 >0.9){
			dec1 = bi1 % 10;
			dec2 = dec2 + dec1*aux;  
			aux = aux * 2;
			bi1 = bi1/10;
				
		}                
        he1 = dec2;
		he2 = dec2;
		he1 = he2%16;
		he2 = he2/16;
		if (he1>=10 || he1<= 15){
	if (he2<10){
					printf ("Resultado da conversa : %i", he2);
				}
				if (he2>=10 || he2<= 15){
					
					if (he2==10){
						printf ("A");
					}	
					if (he2==11){
						printf ("B");
					}
					if (he2==12){
						printf ("C");
					}
					if (he2==13){
						printf ("D");
					}
					if (he2==14){
						printf ("E");
					}if (he2==15){
						printf ("F");
					}
				} 
				if (he1<10){
				printf ("%i", he1);
				} else if (he1>=10 || he1<= 15){
					if (he1==10){
						printf ("A");
					}	
					if (he1==11){
						printf ("B");
					}
					if (he1==12){
						printf ("C");
					}
					if (he1==13){
						printf ("D");
					}
					if (he1==14){
						printf ("E");
					}if (he1==15){
						printf ("F");
					}
				}
            }
        } 

            dec1=0, dec2=0, bi1=0, bi2=0, bi3=0, oc1=0, oc2=0, oc3=0, n=0, cont=0, aux=0, he1=0, he2=0, r=0;
            if (op<1 || op>7){
               printf ("\nOpcao invalida\n");         
            }
            }while (op!=7);
            printf("Voce saiu do conversor");

	
	return 0;
}
