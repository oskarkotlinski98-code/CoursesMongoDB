using CoursesMongoDB.Models;
using MongoDB.Driver;
using MongoDB.Driver.Linq;

namespace CoursesMongoDB.Data
{
    public class MongoCRUD
    {

        private IMongoDatabase db;

        public MongoCRUD(string database)
        {
            var client = new MongoClient();
            db = client.GetDatabase(database);
        }


        // CREATE -ADD
        //public async Task<List<Courses>> AddCourse(string table, Courses course)
        //{
        //    var collection = db.GetCollection<Courses>(table);
        //    await collection.InsertOneAsync(course);
        //    return collection.AsQueryable().ToListAsync();
        //}
        public async Task<Courses> AddCourse(string collectionToUse, Courses course)
        {
            var collection = db.GetCollection<Courses>(collectionToUse);
            await collection.InsertOneAsync(course);
            return course;
        }
        public async Task<List<Courses>> GetAllCourses(string collectionToUse)
        {
            var collection = db.GetCollection<Courses>(collectionToUse);
            var courses = await collection.AsQueryable().ToListAsync();
            return courses;
        }

        public async Task<Courses> GetCourse(string collectionToUse, string id)
        {
            var collection = db.GetCollection<Courses>(collectionToUse);
            var course = await collection.Find(x => x.Id == id).FirstOrDefaultAsync();
            return course;

        }

        public async Task<Courses> UpdateCourse(string collectionToUse, string id,Courses updatedCourse)
        {
            var collection = db.GetCollection<Courses>(collectionToUse);
            updatedCourse.Id = id;

            var result = await collection.ReplaceOneAsync(x => x.Id == id , updatedCourse);
            if (result.MatchedCount == 0)
            {
                return null;
            }
            return updatedCourse;
        }
        public async Task<Courses> DeleteCourse(string collectionToUse, string id)
        {
            var collection = db.GetCollection<Courses>(collectionToUse);
            await collection.DeleteOneAsync(x => x.Id == id);
            return "Course deleted";
        }
    }
}
