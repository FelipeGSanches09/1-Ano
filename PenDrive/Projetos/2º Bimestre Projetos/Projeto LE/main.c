#include <stdio.h>
#include <stdlib.h>

int main() {
    int opcao;
    int numero, expoente, resto, i, resultado;
    int binario, decimal, potencia;

    do {
        printf("\nMenu das conversões de bases\n");
        printf("1.Decimal para Binario\n");
        printf("2. Decimal para Hexadecimal\n");
        printf("3. Decimal para Octal\n");
        printf("4. Octal para Decimal\n");
        printf("5. Binario (8 digitos) para Decimal\n");
        printf("6. Binario (8 digitos) para Hexadecimal\n");
        printf("7. Finalizar\n");
       
	    printf("Escolha uma opção: ");
        scanf("%d", &opcao);

        if (opcao == 1) {
            printf("Digite um número decimal: ");
            scanf("%d", &numero);
            printf("Binario: ");

            potencia = 1;
            while (potencia <= numero) {
                potencia *= 2;
            }
            potencia /= 2;

            while (potencia > 0) {
                if (numero >= potencia) {
                    printf("1");
                    numero -= potencia;
                } else {
                    printf("0");
                }
                potencia /= 2;
            }
            printf("\n");

        } else if (opcao == 2) {
            printf("Digite um numero decimal (até 255): ");
            scanf("%d", &numero);
            if (numero > 255) {
                printf("Numero acima do permitido!\n");
            } else {
                printf("Hexadecimal: ");
                resultado = numero;
                i = 1;
                do {
                    resto = resultado % 16;
                    resultado = resultado / 16;
                    if (resultado == 0 && i == 2)
                        putchar('0');
                    if (resto < 10)
                        putchar(48 + resto);  // ASCII '0' = 48
                    else
                        putchar(55 + resto);  // ASCII 'A' = 65
                    i++;
                } while (resultado != 0);
                printf("\n");
            }

        } else if (opcao == 3) {
            printf("Digite um numero decimal: ");
            scanf("%d", &numero);
            printf("Octal: ");
            potencia = 1;
            while (potencia <= numero) {
                potencia *= 8;
            }
            potencia /= 8;
            while (potencia > 0) {
                printf("%d", numero / potencia);
                numero %= potencia;
                potencia /= 8;
            }
            printf("\n");

        } else if (opcao == 4) {
            printf("Digite um numero em octal (base 8): ");
            scanf("%d", &numero);
            decimal = 0;
            expoente = 1;

            while (numero > 0) {
                resto = numero % 10;
                decimal += expoente * resto;
                expoente *= 8;
                numero /= 10;
            }
            printf("Decimal: %d\n", decimal);

        } else if (opcao == 5) {
            printf("Digite um numero binário de 8 digitos: ");
            scanf("%d", &binario);
            decimal = 0;
            expoente = 1;
            i = 0;
            while (i < 8) {
                resto = binario % 10;
                decimal += resto * expoente;
                expoente *= 2;
                binario /= 10;
                i++;
            }
            printf("Decimal: %d\n", decimal);

        } else if (opcao == 6) {
            printf("Digite um número binario de 8 digitos: ");
            scanf("%d", &binario);
            decimal = 0;
            expoente = 1;
            i = 0;
            while (i < 8) {
                resto = binario % 10;
                decimal += resto * expoente;
                expoente *= 2;
                binario /= 10;
                i++;
            }

            printf("Hexadecimal: ");
            resultado = decimal;
            i = 1;
            do {
                resto = resultado % 16;
                resultado = resultado / 16;
                if (resultado == 0 && i == 2)
                    putchar('0');
                if (resto < 10)
                    putchar(48 + resto);
                else
                    putchar(55 + resto);
                i++;
            } while (resultado != 0);
            printf("\n");

        } else if (opcao == 7) {
            printf("finalizando\n");
        } else {
            printf("Opcao invalida!\n");
        }

    } while (opcao != 7);

    return 0;
}
	
