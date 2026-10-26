#include <Keypad.h>
#include <Wire.h>
#include <Adafruit_GFX.h>
#include <Adafruit_SSD1306.h>

#define ANCHO 128
#define ALTO  64
#define OLED_DIR 0x3C
Adafruit_SSD1306 oled(ANCHO, ALTO, &Wire, -1);

const byte ROWS = 4;
const byte COLS = 4;
char keys[ROWS][COLS] = {
  {'1', '2', '3', '+'},
  {'4', '5', '6', '-'},
  {'7', '8', '9', 'C'},
  {'*', '0', '=', '/'}
};
byte rowPins[ROWS] = {10, 9, 7, 6};
byte colPins[COLS] = {5, 4, 3, 2};
Keypad myKeypad = Keypad(makeKeymap(keys), rowPins, colPins, ROWS, COLS);

String num1 = "";
String num2 = "";
char   op   = 0;
long   answer = 0;
bool   mostrandoResultado = false;
String operacionAnterior = "";

const unsigned long DOBLE_C_MS = 500;
unsigned long tiempoUltimaC = 0;
const byte MAX_DIGITOS = 9;

void mostrar(String operacion, String resultado) {
  oled.clearDisplay();
  oled.setTextColor(SSD1306_WHITE);

  oled.setTextSize(operacion.length() > 10 ? 1 : 2);
  oled.setCursor(0, 4);
  oled.print(operacion);

  if (resultado.length() > 0) {
    oled.drawLine(0, 30, 127, 30, SSD1306_WHITE);
    byte t = resultado.length() > 7 ? 2 : 3;
    int anchoTexto = resultado.length() * 6 * t;
    oled.setTextSize(t);
    oled.setCursor(ANCHO - anchoTexto, 38);
    oled.print(resultado);
  }
  oled.display();
}

String expresion() {
  String e = num1;
  if (op != 0) e += op;
  e += num2;
  return e;
}

void actualizarPantalla() {
  if (mostrandoResultado) mostrar(operacionAnterior, String(answer));
  else mostrar(expresion(), "");
}

void borrarTodo() {
  num1 = "";
  num2 = "";
  op = 0;
  answer = 0;
  mostrandoResultado = false;
  operacionAnterior = "";
}

void usarResultadoComoNum1() {
  num1 = String(answer);
  num2 = "";
  op = 0;
  mostrandoResultado = false;
}

bool calcular() {
  long a = num1.toInt();
  long b = num2.toInt();
  switch (op) {
    case '+': answer = a + b; break;
    case '-': answer = a - b; break;
    case '*': answer = a * b; break;
    case '/':
      if (b == 0) return false;
      answer = a / b;
      break;
  }
  return true;
}

void mostrarError() {
  mostrar(expresion(), "Error");
  borrarTodo();
}

void teclaNumero(char key) {
  if (mostrandoResultado) borrarTodo();
  if (op == 0) {
    if (num1.length() < MAX_DIGITOS) num1 += key;
  } else {
    if (num2.length() < MAX_DIGITOS) num2 += key;
  }
  actualizarPantalla();
}

void teclaOperador(char key) {
  if (mostrandoResultado) {
    usarResultadoComoNum1();
  } else if (num1.length() == 0) {
    return;
  } else if (num2.length() > 0) {
    if (!calcular()) { mostrarError(); return; }
    usarResultadoComoNum1();
  }
  op = key;
  actualizarPantalla();
}

void teclaIgual() {
  if (mostrandoResultado || op == 0 || num2.length() == 0) return;
  if (!calcular()) { mostrarError(); return; }
  operacionAnterior = expresion();
  mostrandoResultado = true;
  actualizarPantalla();
}

void borrarUno() {
  if (mostrandoResultado) usarResultadoComoNum1();
  if (num2.length() > 0)      num2.remove(num2.length() - 1);
  else if (op != 0)           op = 0;
  else if (num1.length() > 0) num1.remove(num1.length() - 1);
  if (num1 == "-") num1 = "";
}

void teclaC() {
  unsigned long ahora = millis();
  if (tiempoUltimaC != 0 && ahora - tiempoUltimaC < DOBLE_C_MS) {
    borrarTodo();
    tiempoUltimaC = 0;
  } else {
    borrarUno();
    tiempoUltimaC = ahora;
  }
  actualizarPantalla();
}

void setup() {
  if (!oled.begin(SSD1306_SWITCHCAPVCC, OLED_DIR)) {
    for (;;);
  }
  oled.clearDisplay();
  oled.setTextColor(SSD1306_WHITE);
  oled.setTextSize(2);
  oled.setCursor(0, 10);
  oled.print("Arduino UNO");
  oled.setCursor(0, 36);
  oled.print("Calculad.");
  oled.display();
  delay(3000);
  actualizarPantalla();
}

void loop() {
  char key = myKeypad.getKey();
  if (key == NO_KEY) return;

  if (key >= '0' && key <= '9') teclaNumero(key);
  else if (key == '+' || key == '-' || key == '*' || key == '/') teclaOperador(key);
  else if (key == '=') teclaIgual();
  else if (key == 'C') teclaC();
}