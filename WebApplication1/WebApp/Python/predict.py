import pickle
import sys

# Load model
model = pickle.load(open("Python/model.pkl", "rb"))

# Get values from C#
cgpa = float(sys.argv[1])
internships = int(sys.argv[2])

# Prediction
prediction = model.predict([[cgpa, internships]])

print(round(prediction[0], 2))