#include <stdio.h>
#include <stdlib.h>


int main(int argc, char *argv[]) {

	int dec, bi1, bi2, oc1, oc2, op, n, cont, aux, he1, he2, r; 

	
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
				do{
				bi1= bi2%2;
				bi2= bi2/2;	
			 printf("%i", bi1);	
                r = bi1*aux;
                aux = aux*10;
  	            printf("%i", r);			
			    
				}while (bi2>=1);
               
			}	
			
			if (op==2){
				printf ("Digite o numero para ser convertido\n");
				scanf ("%i", &n);
				he1= n;
				he2= n;
				he1= he2%16;
				he2= he2/16;
				if (he1>=10 || he1<= 15){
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
					else{
						if (he1<10){
							printf ("%i", he1);
						}
						}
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
						if (he2<10){
							printf ("%i", he2);
						}
				}
					
				
			if (op==3){
				printf ("Digite o numero para ser convertido\n");
				scanf ("%i", &n);
				oc1= n;
				oc2= n;
				do{
				oc1= oc2%8;
				oc2= oc2/8;
				printf ("%i", oc1);	
				}while (oc2>=1);	
			}
			
								
	}while (op!=7);
	return 0;
}
