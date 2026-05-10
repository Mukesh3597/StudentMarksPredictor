import pandas as pd
from sklearn.linear_model import LinearRegression
import pickle

# Load dataset
data = pd.read_csv("../Models/Placement.csv")

# Input and Output
X = data[['CGPA', 'Internships']]
y = data['Salary']

# Train model
model = LinearRegression()
model.fit(X, y)

# Save model
pickle.dump(model, open("model.pkl", "wb"))

print("Model Trained Successfully")