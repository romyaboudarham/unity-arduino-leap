#include <Adafruit_MotorShield.h>

// Create the motor shield object with the default I2C address
Adafruit_MotorShield AFMS = Adafruit_MotorShield();

// Connect stepper motor to motor port #2 (M3 and M4)
Adafruit_StepperMotor *myStepper = AFMS.getStepper(200, 2);

// Position tracking
float currentPosition = 0;
float targetPosition = 0;
const float stepsPerDegree = 200.0 / 360.0;

// Smoothing variables - key changes here
const int maxStepsPerUpdate = 10; // Reduced for smoother movement
const float positionTolerance = 0.2; // Tighter tolerance
const int baseSpeed = 100; // Increased base speed
const int maxSpeed = 200; // Maximum speed for large movements

void setup() {
  Serial.begin(9600);
  
  if (!AFMS.begin()) {
    Serial.println("Could not find Motor Shield. Check wiring.");
    while (1);
  }
  Serial.println("Motor Shield found.");
  
  myStepper->setSpeed(baseSpeed);
  Serial.println("Arduino ready for rotation data");
}

void loop() {
  // Process serial data
  while (Serial.available() > 0) {
    String input = Serial.readStringUntil('\n');
    input.trim();
    
    if (input.length() > 0) {
      targetPosition = input.toFloat();
    }
  }
  
  // Move stepper toward target position
  float positionDifference = targetPosition - currentPosition;
  
  if (abs(positionDifference) > positionTolerance) {
    // Dynamic speed based on distance
    float distance = abs(positionDifference);
    int dynamicSpeed = baseSpeed + (distance * 2); // Speed increases with distance
    dynamicSpeed = min(dynamicSpeed, maxSpeed); // Cap at max speed
    
    myStepper->setSpeed(dynamicSpeed);
    
    // Calculate steps needed
    float stepsToMove = positionDifference * stepsPerDegree;
    
    // Smaller steps for smoother movement
    if (stepsToMove > maxStepsPerUpdate) {
      stepsToMove = maxStepsPerUpdate;
    } else if (stepsToMove < -maxStepsPerUpdate) {
      stepsToMove = -maxStepsPerUpdate;
    }
    
    // Move stepper
    int steps = round(abs(stepsToMove));
    if (steps > 0) {
      // Use MICROSTEP for smoother movement
      if (stepsToMove > 0) {
        myStepper->step(steps, FORWARD, MICROSTEP);
        currentPosition += steps / stepsPerDegree;
      } else {
        myStepper->step(steps, BACKWARD, MICROSTEP);
        currentPosition -= steps / stepsPerDegree;
      }
    }
  }
  
  // No delay for maximum responsiveness
  // delay(5); // Remove this
}