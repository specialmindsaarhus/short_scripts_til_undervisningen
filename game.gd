func _ready():
	print("ready")
	if FileAccess.file_exists(file_location):
		var jsonFile = FileAccess.open(file_location, FileAccess.READ)
		game_data = JSON.parse_string(jsonFile.get_as_text())
		jsonFile.close()
		print("file loaded", game_data)
	else:
		print("save file not found")



#hvad gør koden??
#hvordan logger den udviklingen i koden??